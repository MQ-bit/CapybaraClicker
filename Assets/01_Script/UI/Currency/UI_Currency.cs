using TMPro;
using UnityEngine;

// GameManager의 골드·젬이 바뀔 때만 화면 숫자를 갱신한다
public class UI_Currency : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _goldText;
    [SerializeField] private TextMeshProUGUI _gemText;

    private void Start()
    {
        // 재화 변경 이벤트를 구독하고 처음 값을 한 번 그린다.
        GameManager.Instance.OnCurrencyChanged += Refresh;
        Refresh();
    }

    private void OnDestroy()
    {
        // 매니저가 먼저 사라졌을 수 있으니 확인하고 구독을 푼다.
        if (GameManager.Instance != null)
        {
            GameManager.Instance.OnCurrencyChanged -= Refresh;
        }
    }

    private void Refresh()
    {
        // 골드와 젬을 1.50K처럼 줄여 적는다.
        _goldText.text = GameManager.Instance.Gold.ToFormattedString();
        _gemText.text = GameManager.Instance.Gem.ToFormattedString();
    }
}
