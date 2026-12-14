using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.Networking;

// 서버의 출석 보상 테이블 JSON을 UniTask로 받아 JsonUtility로 읽고 Console에 찍는 연습 스크립트.
public class RewardRequestTest : MonoBehaviour
{
    [SerializeField] private string _url = "http://127.0.0.1:8000/tables/attendance_reward";

    private async void Start()
    {
        using UnityWebRequest request = UnityWebRequest.Get(_url);

        // UniTask는 요청이 실패하면 UnityWebRequestException을 던지므로, 받아서 이유를 찍고 끝낸다.
        try
        {
            await request.SendWebRequest();
        }
        catch (UnityWebRequestException exception)
        {
            Debug.LogError($"출석 보상 테이블을 받지 못했습니다: {exception.Result}, {exception.Error}");
            return;
        }

        // 요청에 성공하면 응답 본문을 출석 보상 테이블로 바꾼다.
        string json = request.downloadHandler.text;
        AttendanceRewardTableDTO table = JsonUtility.FromJson<AttendanceRewardTableDTO>(json);

        // 보상을 한 줄씩 찍는다.
        foreach (AttendanceRewardDTO reward in table.rewards)
        {
            Debug.Log($"{reward.day}일차 보상: {reward.type} {reward.amount}");
        }
    }
}
