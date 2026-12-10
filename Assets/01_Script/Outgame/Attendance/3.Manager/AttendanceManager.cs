using System;
using UnityEngine;
using UnityEngine.SceneManagement;

// 로그인한 계정의 출석 상태를 들고, 읽기용 파생 값과 서버에서 받은 7칸 보상을 내어 주는 싱글톤 클래스.
public class AttendanceManager : SingletonBehaviour<AttendanceManager>
{
    private const string LoginSceneName = "LoginScene";

    // 출석 보상 표 CSV를 돌려주는 게임 서버 주소.
    [SerializeField] private string _rewardTableUrl = "http://127.0.0.1:8000/tables/attendance";

    // 서버에서 받은 보상 표. 받기 전이나 받지 못했으면 null이다.
    private AttendanceRewardTable _rewardTable;

    // 오늘 날짜를 내어 주는 곳. 파생 값을 읽을 때마다 한 번 묻는다(ADR-3).
    private IDateProvider _dateProvider;

    // 로그인한 계정의 출석을 불러오는 저장소. 로그인하지 않았으면 null이다.
    private IAttendanceRepository _repository;

    private Attendance _attendance;

    // 마지막으로 확인한 「오늘 받을 수 있는가」. 앱 복귀 때 이 값과 비교해 달라졌을 때만 알린다(ADR-5).
    private bool _lastCanClaim;

    // 출석 상태가 바뀌거나, 앱 복귀 때 받을 수 있는 상태가 달라지거나, 보상 표를 받으면 바뀐 뒤의 출석을 담아 호출되는 이벤트.
    public event Action<IReadOnlyAttendance> OnAttendanceChanged;

    public IReadOnlyAttendance Current => _attendance;

    public bool HasRewardTable => _rewardTable != null;

    // 보상 표가 없으면 줄 보상을 알 수 없으니 받을 수 없다.
    public bool CanClaim => HasRewardTable && _attendance.CanClaim(_dateProvider.Today);

    public int? ClaimableDay => _attendance.GetClaimableDay(_dateProvider.Today);

    public int CheckedCount => _attendance.GetCheckedCount(_dateProvider.Today);

    public Currency GetReward(int day)
    {
        // 보상 표를 아직 받지 못했으면 읽을 수 없다.
        if (!HasRewardTable)
        {
            throw new InvalidOperationException("출석 보상 표를 아직 받지 못했습니다.");
        }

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

    private void OnRewardTableLoaded(AttendanceRewardTable table)
    {
        // 받은 표를 들고, 이제 받을 수 있는지를 다시 기억한다.
        _rewardTable = table;
        _lastCanClaim = CanClaim;

        // 보상과 받을 수 있는 상태가 바뀌었으니 구독자에게 알린다.
        OnAttendanceChanged?.Invoke(_attendance);
    }

    private void OnRewardTableFailed(string reason)
    {
        // 받지 못한 이유를 남긴다. 표가 없으니 수령은 막힌 채로 둔다.
        Debug.LogError(reason);
    }

    protected override void OnAwake()
    {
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

        // 앱 복귀 때 비교할 처음 값으로 지금 받을 수 있는지를 기억한다. 표를 받기 전이라 false다.
        _lastCanClaim = CanClaim;

        // 서버에서 보상 표를 받기 시작한다. 결과는 OnRewardTableLoaded나 OnRewardTableFailed로 온다.
        IAttendanceRewardTableRepository rewardTableRepository = new ServerAttendanceRewardTableRepository(_rewardTableUrl);
        StartCoroutine(rewardTableRepository.Load(OnRewardTableLoaded, OnRewardTableFailed));
    }
}
