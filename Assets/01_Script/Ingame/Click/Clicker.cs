using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class Clicker : MonoBehaviour
{
    private void Update()
    {
        HandleClick();
    }

    private void HandleClick()
    {
        // 이번 프레임에 누름을 뗐는지 확인
        Pointer pointer = Pointer.current;
        if (pointer == null || !pointer.press.wasReleasedThisFrame)
        {
            return;
        }

        // UI 위를 눌렀으면 UI가 받은 입력이므로 카피바라는 때리지 않는다.
        if (IsPointerOverUI(pointer))
        {
            return;
        }

        // 스크린 좌표계를 월드 좌표계로
        Vector2 screenPosition = pointer.position.ReadValue();
        Vector2 worldPosition = Camera.main.ScreenToWorldPoint(screenPosition);

        // 콜라이더 감지
        Collider2D hitCollider = Physics2D.OverlapPoint(worldPosition);
        if (hitCollider == null)
        {
            return;
        }

        // 카피바라 확인 및 때리기
        if (hitCollider.TryGetComponent(out Capybara capybara))
        {
            capybara.Hit(UpgradeManager.Instance.ClickPower, worldPosition, ClickType.Manual);
        }
    }

    // 누른 포인터가 UI 위에 있는지 확인한다.
    private static bool IsPointerOverUI(Pointer pointer)
    {
        // EventSystem이 없으면 UI가 없는 것으로 본다.
        EventSystem eventSystem = EventSystem.current;
        if (eventSystem == null)
        {
            return false;
        }

        // 터치는 손가락 번호로, 마우스는 기본 포인터로 UI 위인지 묻는다.
        if (pointer is Touchscreen touchscreen)
        {
            return eventSystem.IsPointerOverGameObject(touchscreen.primaryTouch.touchId.ReadValue());
        }

        return eventSystem.IsPointerOverGameObject();
    }
}