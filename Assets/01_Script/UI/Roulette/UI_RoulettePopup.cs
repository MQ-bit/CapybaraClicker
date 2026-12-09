using TMPro;
using UnityEngine;
using UnityEngine.UI;

// 룰렛 창에서 여섯 칸 수량, 남은 횟수, 안내 문구, 돌리기 버튼 활성 여부, 닫기를 그리는 UI 클래스.
public class UI_RoulettePopup : MonoBehaviour
{
    private const string ReadyMessage = "룰렛을 돌려 보세요!";

    // Amount0부터 Amount5까지 칸 순서대로 넣는다.
    [SerializeField] private TextMeshProUGUI[] _amountTexts;
    [SerializeField] private TextMeshProUGUI _remainingText;
    [SerializeField] private TextMeshProUGUI _messageText;
    [SerializeField] private Button _spinButton;
    [SerializeField] private Button _closeButton;

    private readonly SpinRouletteUseCase _spinUseCase = new SpinRouletteUseCase();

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
        // 닫기 버튼 클릭을 받을 함수를 연결한다.
        _closeButton.onClick.AddListener(Close);

        // 현재 상태로 한 번 그린다.
        Refresh();
    }

    private void OnDestroy()
    {
        // 닫기 버튼 클릭 구독을 해제한다.
        if (_closeButton != null)
        {
            _closeButton.onClick.RemoveListener(Close);
        }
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
        _messageText.text = ReadyMessage;
        _spinButton.interactable = _spinUseCase.CanExecute();
    }
}
