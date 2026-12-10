using System;
using System.Collections;
using UnityEngine.Networking;

// 게임 서버에서 출석 보상 CSV를 받아 보상 표로 읽어 오는 저장소.
public class ServerAttendanceRewardTableRepository : IAttendanceRewardTableRepository
{
    // 보상 표 CSV를 돌려주는 서버 주소.
    private readonly string _url;

    public ServerAttendanceRewardTableRepository(string url)
    {
        // 주소가 없으면 요청을 보낼 수 없다.
        if (string.IsNullOrEmpty(url))
        {
            throw new ArgumentException("보상 표 주소가 비어 있습니다.", nameof(url));
        }

        // 요청할 주소를 기억한다.
        _url = url;
    }

    public IEnumerator Load(Action<AttendanceRewardTable> onLoaded, Action<string> onFailed)
    {
        // 주소로 GET 요청을 보내고 응답이 올 때까지 기다린다.
        using UnityWebRequest request = UnityWebRequest.Get(_url);
        yield return request.SendWebRequest();

        // 받지 못했으면 이유를 넘기고 끝낸다.
        if (request.result != UnityWebRequest.Result.Success)
        {
            onFailed($"출석 보상 표를 받지 못했습니다({_url}): {request.result}, {request.error}");
            yield break;
        }

        // 받은 CSV를 보상 표로 읽는다. 규칙에 맞지 않으면 이유를 넘기고 끝낸다.
        AttendanceRewardTable table;
        try
        {
            table = AttendanceRewardTable.Parse(request.downloadHandler.text);
        }
        catch (FormatException e)
        {
            onFailed(e.Message);
            yield break;
        }

        // 읽은 표를 넘긴다.
        onLoaded(table);
    }
}
