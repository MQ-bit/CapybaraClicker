using UnityEngine;

// Gemini 커밋 리뷰 워크플로가 도는지 확인하려고 넣은 임시 스크립트. 확인이 끝나면 지운다.
public class GeminiReviewCheck : MonoBehaviour
{
    [SerializeField] private string _message = "Gemini review check";

    private void Start()
    {
        // 확인용 메시지를 Console에 남긴다.
        Debug.Log(_message);
    }
}
