using UnityEngine;

// 자기와 자식에 붙은 IFeedback을 모아 한 번에 재생하는 컨테이너.
public class FeedbackContainer : MonoBehaviour
{
    private IFeedback[] _feedbacks;

    private void Awake()
    {
        // 자기와 자식에 붙은 연출 컴포넌트를 모두 찾아 둔다.
        _feedbacks = GetComponentsInChildren<IFeedback>();
    }

    public void Play(ClickInfo clickInfo)
    {
        // 모아 둔 연출을 차례로 재생한다.
        foreach (IFeedback feedback in _feedbacks)
        {
            feedback.Play(clickInfo);
        }
    }
}
