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

    public void Hit(double damage)
    {
        // 대미지가 0 이하면 아무것도 하지 않는다.
        if (damage <= 0)
        {
            return;
        }

        // 대미지만큼 골드를 올린다.
        GameManager.Instance.AddGold(damage);

        // 피격 연출을 재생한다.
        _feedbackContainer.Play();
    }
}
