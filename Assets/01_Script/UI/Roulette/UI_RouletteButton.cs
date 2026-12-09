using UnityEngine;
using UnityEngine.UI;

// HUD의 룰렛 버튼을 누르면 룰렛 창을 여는 UI 클래스.
public class UI_RouletteButton : MonoBehaviour
{
    [SerializeField] private Button _button;
    [SerializeField] private UI_RoulettePopup _popup;

    private void Start()
    {
        // 버튼 클릭을 받을 함수를 연결한다.
        _button.onClick.AddListener(OnButtonClicked);
    }

    private void OnDestroy()
    {
        // 버튼 클릭 구독을 해제한다.
        if (_button != null)
        {
            _button.onClick.RemoveListener(OnButtonClicked);
        }
    }

    private void OnButtonClicked()
    {
        // 룰렛 창을 연다.
        _popup.Open();
    }
}
