using UnityEngine;
using UnityEngine.UI;

// HUD의 출석 버튼을 누르면 출석 창을 열고, 오늘 받을 수 있을 때만 빨간 점을 켜는 UI 클래스.
public class UI_AttendanceButton : MonoBehaviour
{
    [SerializeField] private Button _button;
    [SerializeField] private UI_AttendancePopup _popup;
    [SerializeField] private GameObject _redDot;

    private void Start()
    {
        // 버튼 클릭을 받을 함수를 연결한다.
        _button.onClick.AddListener(OnButtonClicked);

        // 출석 변경 이벤트를 구독한다.
        AttendanceManager.Instance.OnAttendanceChanged += OnAttendanceChanged;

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
        if (AttendanceManager.Instance == null)
        {
            return;
        }

        // 출석 변경 이벤트 구독을 해제한다.
        AttendanceManager.Instance.OnAttendanceChanged -= OnAttendanceChanged;
    }

    private void OnButtonClicked()
    {
        // 출석 창을 연다.
        _popup.Open();
    }

    private void OnAttendanceChanged(IReadOnlyAttendance attendance)
    {
        // 출석 상태가 바뀌면 빨간 점을 다시 맞춘다.
        RefreshRedDot();
    }

    private void RefreshRedDot()
    {
        // 오늘 받을 수 있을 때만 빨간 점을 켠다.
        _redDot.SetActive(AttendanceManager.Instance.CanClaim);
    }
}
