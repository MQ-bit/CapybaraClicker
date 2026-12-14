using System;

// 서버의 계산 응답 {"result": 33}과 같은 모양. JsonUtility는 필드 이름으로 JSON 키를 맞추므로 이름을 바꾸면 값이 비어 버린다.
[Serializable]
public class CalculateResult
{
    public float result;
}
