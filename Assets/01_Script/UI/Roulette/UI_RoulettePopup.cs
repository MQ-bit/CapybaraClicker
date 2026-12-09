using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// 룰렛 창에서 여섯 칸 수량, 남은 횟수, 안내 문구, 돌리기 버튼 활성 여부, 닫기, 판 돌리기 연출을 맡는 UI 클래스.
public class UI_RoulettePopup : MonoBehaviour
{
    private const string ReadyMessage = "룰렛을 돌려 보세요!";
    private const string DoneMessage = "오늘은 다 돌렸어요. 내일 또 오세요!";

    // 판은 3초 동안 시계 방향으로 5바퀴를 더 돌고, 칸 하나는 60도다(ADR-8).
    private const float SpinDuration = 3f;
    private const int ExtraTurns = 5;
    private const float SliceAngle = 360f / RouletteRewardTableSO.SliceCount;

    // Amount0부터 Amount5까지 칸 순서대로 넣는다.
    [SerializeField] private TextMeshProUGUI[] _amountTexts;
    [SerializeField] private TextMeshProUGUI _remainingText;
    [SerializeField] private TextMeshProUGUI _messageText;
    [SerializeField] private Button _spinButton;
    [SerializeField] private Button _closeButton;
    [SerializeField] private RectTransform _wheel;

    private readonly SpinRouletteUseCase _spinUseCase = new SpinRouletteUseCase();

    private Tween _spinTween;

    private void OnEnable()
    {
        // 창이 열릴 때마다 현재 값으로 프리팹의 임시 글자를 덮어쓴다. 매니저가 아직 없으면 Start에서 맞춘다.
        if (RouletteManager.Instance != null)
        {
            Refresh();
        }
    }

    private void Start()
    {
        // 룰렛 변경 이벤트와 돌린 칸 이벤트를 구독한다.
        RouletteManager.Instance.OnRouletteChanged += OnRouletteChanged;
        RouletteManager.Instance.OnSpun += OnSpun;

        // 돌리기 버튼과 닫기 버튼 클릭을 받을 함수를 연결한다.
        _spinButton.onClick.AddListener(OnSpinButtonClicked);
        _closeButton.onClick.AddListener(Close);

        // 현재 상태로 한 번 그린다.
        Refresh();
    }

    private void OnDisable()
    {
        // 씬이 바뀌어 꺼질 때 도는 트윈이 남지 않게 멈춘다.
        _spinTween?.Kill();
        _spinTween = null;
    }

    private void OnDestroy()
    {
        // 버튼 클릭 구독을 해제한다.
        if (_spinButton != null)
        {
            _spinButton.onClick.RemoveListener(OnSpinButtonClicked);
        }

        if (_closeButton != null)
        {
            _closeButton.onClick.RemoveListener(Close);
        }

        // 인스턴스가 이미 사라졌으면 해제할 것이 없다.
        if (RouletteManager.Instance == null)
        {
            return;
        }

        // 룰렛 이벤트 구독을 해제한다.
        RouletteManager.Instance.OnRouletteChanged -= OnRouletteChanged;
        RouletteManager.Instance.OnSpun -= OnSpun;
    }

    public void Open()
    {
        // 창을 연다. 다시 그리기는 OnEnable이 맡는다.
        gameObject.SetActive(true);
    }

    public void Close()
    {
        // 창을 닫는다.
        gameObject.SetActive(false);
    }

    private void OnSpinButtonClicked()
    {
        // 누름은 유스케이스에 넘기기만 한다. 판은 OnSpun을 받아 돌린다.
        _spinUseCase.Execute();
    }

    private void OnRouletteChanged(IReadOnlyRoulette roulette)
    {
        // 판이 도는 중이면 버튼을 켜지 않게 다시 그리지 않는다. 멈춘 뒤 ShowResult가 현재 값으로 다시 그린다(ADR-8).
        if (_spinTween != null)
        {
            return;
        }

        // 바뀐 남은 횟수로 다시 그린다.
        Refresh();
    }

    private void OnSpun(int slice)
    {
        // 도는 동안 두 버튼을 끄고 안내 문구를 비운다.
        _spinButton.interactable = false;
        _closeButton.interactable = false;
        _messageText.text = string.Empty;

        // 칸 k의 가운데(위에서 반시계 방향 30 + 60k도)가 Pin 아래에 오도록, 지금 각도에서 시계 방향으로 남은 만큼과 5바퀴를 더 돈다.
        float targetAngle = -(SliceAngle / 2f + SliceAngle * slice);
        float remainingAngle = Mathf.Repeat(_wheel.localEulerAngles.z - targetAngle, 360f);
        float rotation = -(remainingAngle + 360f * ExtraTurns);

        // 감속하며 돌고, 멈추면 결과를 보인다.
        _spinTween = _wheel.DOLocalRotate(new Vector3(0f, 0f, rotation), SpinDuration, RotateMode.LocalAxisAdd)
            .SetEase(Ease.OutQuart)
            .OnComplete(() => ShowResult(slice));
    }

    private void ShowResult(int slice)
    {
        // 도는 동안 미룬 변경(예: 자정이 지남)까지 담아 현재 값으로 다시 그리고 닫기 버튼을 켠다.
        _spinTween = null;
        Refresh();
        _closeButton.interactable = true;

        // 멈춘 칸의 보상으로 결과 문구를 보인다.
        Currency reward = RouletteManager.Instance.GetReward(slice);
        _messageText.text = $"{GetCurrencyName(reward.Type)} {reward.ToFormattedString()}개를 받았어요!";
    }

    private void Refresh()
    {
        // 여섯 칸에 보상 표의 수량을 적는다.
        RouletteManager manager = RouletteManager.Instance;
        for (int i = 0; i < _amountTexts.Length; i++)
        {
            _amountTexts[i].text = manager.GetReward(i).ToFormattedString();
        }

        // 남은 횟수와 안내 문구를 적고, 돌릴 수 있을 때만 돌리기 버튼을 켠다.
        _remainingText.text = $"남은 횟수: {manager.RemainingCount}/{manager.DailySpinCount}";
        _messageText.text = manager.CanSpin ? ReadyMessage : DoneMessage;
        _spinButton.interactable = _spinUseCase.CanExecute();
    }

    private static string GetCurrencyName(CurrencyType type)
    {
        // 보상 표 검사(Validate)가 골드와 젬만 허용하므로 둘만 나눈다.
        return type == CurrencyType.Gold ? "골드" : "젬";
    }
}
