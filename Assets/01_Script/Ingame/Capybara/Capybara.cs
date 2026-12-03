using UnityEngine;

// 클릭으로 맞는 카피바라. 맞으면 대미지만큼 골드를 올리고, 움찔하며 빨갛게 번쩍인다.
public class Capybara : MonoBehaviour
{
    private IFeedback[] _feedbacks;

    private void Awake()
    {
        _feedbacks = GetComponentsInChildren<IFeedback>();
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

        foreach (var feedback in _feedbacks)
        {
            feedback.Play();
        }
    }
}