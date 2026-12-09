using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

// 로그인한 계정의 룰렛 상태를 들고, 오늘 남은 횟수와 칸 보상을 내어 주는 싱글톤 클래스.
public class RouletteManager : SingletonBehaviour<RouletteManager>
{
    private const string LoginSceneName = "LoginScene";

    [SerializeField] private RouletteRewardTableSO _rewardTable;

    // 오늘 날짜를 내어 주는 곳. 파생 값을 읽을 때마다 한 번 묻는다(ADR-4).
    private IDateProvider _dateProvider;

    private Roulette _roulette;

    // 로그인한 계정의 저장소. 로그인하지 않았으면 null이라 저장을 건너뛴다.
    private IRouletteRepository _repository;

    // 마지막으로 알린 남은 횟수. 앱 복귀 때 이 값과 비교해 달라졌을 때만 알린다(ADR-6).
    private int _lastRemainingCount;

    // 룰렛 상태가 바뀌면 바뀐 뒤의 룰렛을 담아 호출되는 이벤트.
    public event Action<IReadOnlyRoulette> OnRouletteChanged;

    // 돌린 칸 번호(0~5)를 담아 호출되는 이벤트. 화면이 이 칸으로 판을 돌린다(ADR-5).
    public event Action<int> OnSpun;

    public IReadOnlyRoulette Current => _roulette;

    public int DailySpinCount => _roulette.DailySpinCount;

    public int RemainingCount => _roulette.GetRemainingCount(_dateProvider.Today);

    public bool CanSpin => _roulette.CanSpin(_dateProvider.Today);

    public Currency GetReward(int slice)
    {
        // 보상 표에서 그 칸의 보상을 읽는다.
        return _rewardTable.GetReward(slice);
    }

    public bool TrySpin(out int slice)
    {
        // 오늘 날짜를 한 번만 읽어 횟수를 기록한다(ADR-4). 오늘 돌릴 수 없으면 칸 없이 끝낸다.
        DateTime today = _dateProvider.Today;
        slice = -1;
        if (!_roulette.TrySpin(today))
        {
            return false;
        }

        // 가중치 합 안에서 굴린 값으로 칸을 고른다(ADR-1).
        slice = _rewardTable.PickSlice(UnityEngine.Random.Range(0, _rewardTable.TotalWeight));

        // 바뀐 두 값을 함께 저장한다. 저장소가 없으면(로그인하지 않음) 건너뛴다.
        _repository?.Save(_roulette);

        // 같은 날 앱 복귀 때 다시 알리지 않게 돌린 뒤의 남은 횟수를 기억해 둔다.
        _lastRemainingCount = _roulette.GetRemainingCount(today);

        // 상태 변경을 먼저 알린다. 반대 순서면 화면이 판을 돌리기 시작한 뒤 다시 그려 버튼을 켠다.
        OnRouletteChanged?.Invoke(_roulette);
        OnSpun?.Invoke(slice);
        return true;
    }

    private void OnApplicationFocus(bool hasFocus)
    {
        // 앱이 뒤로 갈 때나 아직 룰렛을 불러오기 전이면 할 일이 없다.
        if (!hasFocus || _roulette == null)
        {
            return;
        }

        // 오늘 날짜로 남은 횟수를 다시 계산해 마지막으로 알린 값과 같으면 알리지 않는다(시작 때, 같은 날, Game 뷰 포커스).
        int remainingCount = RemainingCount;
        if (remainingCount == _lastRemainingCount)
        {
            return;
        }

        // 달라졌으면 기억하고 구독자에게 한 번 알린다.
        _lastRemainingCount = remainingCount;
        OnRouletteChanged?.Invoke(_roulette);
    }

    protected override void OnAwake()
    {
        // 보상 표가 규칙에 맞지 않으면 틀린 점을 모두 적어 예외를 던진다.
        IReadOnlyList<string> errors = RouletteRewardTableSO.Validate(_rewardTable);
        if (errors.Count > 0)
        {
            throw new InvalidOperationException("룰렛 보상 표가 규칙에 맞지 않습니다.\n" + string.Join("\n", errors));
        }

        // 오늘 날짜는 출석과 같은 기기 시계에서 읽는다(ADR-2).
        _dateProvider = new DeviceDateProvider();

        // 로그인한 계정이 없으면(GameScene을 바로 플레이) 경고를 남기고 LoginScene을 연다.
        AccountManager account = AccountManager.Instance;
        if (account == null || !account.IsLoggedIn)
        {
            Debug.LogWarning("로그인한 계정이 없어 LoginScene을 엽니다.");
            SceneManager.LoadScene(LoginSceneName);

            // 씬이 바뀌기 전까지 읽을 수 있게 처음 상태로 둔다.
            _roulette = new Roulette(_rewardTable.DailySpinCount);
            return;
        }

        // 로그인한 계정의 이메일로 저장소를 만들어 저장된 룰렛을 불러온다.
        _repository = new PlayerPrefsRouletteRepository(account.Email, _rewardTable.DailySpinCount);
        _roulette = _repository.Load();

        // 앱 복귀 때 비교할 처음 값으로 지금 남은 횟수를 기억한다.
        _lastRemainingCount = RemainingCount;
    }
}
