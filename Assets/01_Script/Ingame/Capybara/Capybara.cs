using UnityEngine;

// 클릭으로 맞는 카피바라. 맞으면 대미지만큼 골드를 올리고, 움찔하며 빨갛게 번쩍인다.
[RequireComponent(typeof(FeedbackContainer))]
public class Capybara : MonoBehaviour
{
    private FeedbackContainer _feedbackContainer;

    private void Awake()
    {
        // 피격 연출을 모아 둔 컨테이너를 찾아 둔다.
        _feedbackContainer = GetComponent<FeedbackContainer>();
    }

    public void Hit(double damage, Vector2 hitPosition, ClickType clickType)
    {
        // 대미지가 0 이하면 아무것도 하지 않는다.
        if (damage <= 0)
        {
            return;
        }

        // 대미지만큼 골드를 올린다.
        CurrencyManager.Instance.Add(new Currency(CurrencyType.Gold, damage));

        // 이번 클릭 정보를 만들어 피격 연출에 넘긴다.
        ClickInfo clickInfo = new ClickInfo(damage, hitPosition, clickType);
        _feedbackContainer.Play(clickInfo);
    }
}
