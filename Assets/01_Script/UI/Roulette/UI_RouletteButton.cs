using UnityEngine;
using UnityEngine.UI;

// HUD의 룰렛 버튼을 누르면 룰렛 창을 열고, 오늘 돌릴 수 있을 때만 빨간 점을 켜는 UI 클래스.
public class UI_RouletteButton : MonoBehaviour
{
    [SerializeField] private Button _button;
    [SerializeField] private UI_RoulettePopup _popup;
    [SerializeField] private GameObject _redDot;

    private void Start()
    {
        // 버튼 클릭을 받을 함수를 연결한다.
        _button.onClick.AddListener(OnButtonClicked);

        // 룰렛 변경 이벤트를 구독한다.
        RouletteManager.Instance.OnRouletteChanged += OnRouletteChanged;

        // 현재 상태로 빨간 점을 한 번 맞춘다.
        RefreshRedDot();
    }

    private void OnDestroy()
    {
        // 버튼 클릭 구독을 해제한다.
        if (_button != null)
        {
            _button.onClick.RemoveListener(OnButtonClicked);
        }

        // 매니저가 이미 사라졌으면 해제할 것이 없다.
        if (RouletteManager.Instance == null)
        {
            return;
        }

        // 룰렛 변경 이벤트 구독을 해제한다.
        RouletteManager.Instance.OnRouletteChanged -= OnRouletteChanged;
    }

    private void OnButtonClicked()
    {
        // 룰렛 창을 연다.
        _popup.Open();
    }

    private void OnRouletteChanged(IReadOnlyRoulette roulette)
    {
        // 룰렛 상태가 바뀌면 빨간 점을 다시 맞춘다.
        RefreshRedDot();
    }

    private void RefreshRedDot()
    {
        // 오늘 남은 횟수가 1 이상일 때만 빨간 점을 켠다.
        _redDot.SetActive(RouletteManager.Instance.CanSpin);
    }
}
