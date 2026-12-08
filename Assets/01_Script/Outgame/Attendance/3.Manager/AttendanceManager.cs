using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

// 로그인한 계정의 출석 상태를 들고, 읽기용 파생 값과 7칸 보상을 내어 주는 싱글톤 클래스.
public class AttendanceManager : SingletonBehaviour<AttendanceManager>
{
    private const string LoginSceneName = "LoginScene";

    [SerializeField] private AttendanceRewardTableSO _rewardTable;

    // 오늘 날짜를 내어 주는 곳. 파생 값을 읽을 때마다 한 번 묻는다(ADR-3).
    private IDateProvider _dateProvider;

    // 로그인한 계정의 출석을 불러오는 저장소. 로그인하지 않았으면 null이다.
    private IAttendanceRepository _repository;

    private Attendance _attendance;

    // 마지막으로 확인한 「오늘 받을 수 있는가」. 앱 복귀 때 이 값과 비교해 달라졌을 때만 알린다(ADR-5).
    private bool _lastCanClaim;

    // 출석 상태가 바뀌거나 앱 복귀 때 받을 수 있는 상태가 달라지면 바뀐 뒤의 출석을 담아 호출되는 이벤트.
    public event Action<IReadOnlyAttendance> OnAttendanceChanged;

    public IReadOnlyAttendance Current => _attendance;

    public bool CanClaim => _attendance.CanClaim(_dateProvider.Today);

    public int? ClaimableDay => _attendance.GetClaimableDay(_dateProvider.Today);

    public int CheckedCount => _attendance.GetCheckedCount(_dateProvider.Today);

    public Currency GetReward(int day)
    {
        // 보상 표에서 그 일차의 보상을 읽는다.
        return _rewardTable.GetReward(day);
    }

    public bool TryClaim()
    {
        // 오늘 날짜를 한 번만 읽어 수령한다(ADR-4). 오늘 이미 받았으면 알리지 않고 끝낸다.
        if (!_attendance.TryClaim(_dateProvider.Today))
        {
            return false;
        }

        // 바뀐 두 값을 함께 저장한다. 저장소가 없으면(로그인하지 않음) 건너뛴다.
        _repository?.Save(_attendance);

        // 방금 받았으니 오늘은 더 받을 수 없다. 같은 날 앱 복귀 때 다시 알리지 않게 기억해 둔다.
        _lastCanClaim = false;

        // 바뀐 뒤의 출석을 구독자에게 알린다.
        OnAttendanceChanged?.Invoke(_attendance);
        return true;
    }

    private void OnApplicationFocus(bool hasFocus)
    {
        // 앱이 뒤로 갈 때나 아직 출석을 불러오기 전이면 할 일이 없다.
        if (!hasFocus || _attendance == null)
        {
            return;
        }

        // 오늘 날짜로 다시 판정해 받을 수 있는 상태가 그대로면 알리지 않는다(시작 때, 같은 날, Game 뷰 포커스).
        bool canClaim = CanClaim;
        if (canClaim == _lastCanClaim)
        {
            return;
        }

        // 달라졌으면 기억하고 구독자에게 한 번 알린다.
        _lastCanClaim = canClaim;
        OnAttendanceChanged?.Invoke(_attendance);
    }

    protected override void OnAwake()
    {
        // 보상 표가 규칙에 맞지 않으면 틀린 점을 모두 적어 예외를 던진다.
        IReadOnlyList<string> errors = AttendanceRewardTableSO.Validate(_rewardTable);
        if (errors.Count > 0)
        {
            throw new InvalidOperationException("출석 보상 표가 규칙에 맞지 않습니다.\n" + string.Join("\n", errors));
        }

        // 오늘 날짜는 기기 시계에서 읽는다(ADR-1).
        _dateProvider = new DeviceDateProvider();

        // 로그인한 계정이 없으면(GameScene을 바로 플레이) 경고를 남기고 LoginScene을 연다.
        AccountManager account = AccountManager.Instance;
        if (account == null || !account.IsLoggedIn)
        {
            Debug.LogWarning("로그인한 계정이 없어 LoginScene을 엽니다.");
            SceneManager.LoadScene(LoginSceneName);
        }
        else
        {
            // 로그인한 계정의 이메일로 출석을 불러올 저장소를 만든다.
            _repository = new PlayerPrefsAttendanceRepository(account.Email);
        }

        // 저장된 출석을 불러온다. 저장소가 없으면 씬이 바뀌기 전까지 읽을 수 있게 0칸으로 둔다.
        _attendance = _repository != null ? _repository.Load() : new Attendance();

        // 앱 복귀 때 비교할 처음 값으로 지금 받을 수 있는지를 기억한다.
        _lastCanClaim = CanClaim;
    }
}
