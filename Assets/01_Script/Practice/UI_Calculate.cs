using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;

// 두 입력칸의 정수를 서버의 사칙연산 API로 보내고, 서버가 계산한 결과를 글자로 보여 주는 계산기 UI 클래스.
public class UI_Calculate : MonoBehaviour
{
    [SerializeField] private string _baseUrl = "http://127.0.0.1:8000";

    [SerializeField] private TMP_InputField _number1Input;
    [SerializeField] private TMP_InputField _number2Input;
    [SerializeField] private Button _addButton;
    [SerializeField] private Button _subButton;
    [SerializeField] private Button _mulButton;
    [SerializeField] private Button _divButton;
    [SerializeField] private TextMeshProUGUI _resultText;

    private void Start()
    {
        // 처음에는 결과 글을 비워 둔다.
        _resultText.text = string.Empty;

        // 버튼마다 서버 주소의 연산 이름과 화면에 보일 기호를 정해 연결한다.
        _addButton.onClick.AddListener(() => Calculate("add", "+"));
        _subButton.onClick.AddListener(() => Calculate("sub", "-"));
        _mulButton.onClick.AddListener(() => Calculate("mul", "*"));
        _divButton.onClick.AddListener(() => Calculate("div", "/"));
    }

    private void Calculate(string operation, string symbol)
    {
        // 두 칸이 정수가 아니면 서버에 보내지 않고 안내한다.
        if (!int.TryParse(_number1Input.text, out int number1) || !int.TryParse(_number2Input.text, out int number2))
        {
            _resultText.text = "정수 두 개를 입력하세요.";
            return;
        }

        // 계산은 서버에 맡기고 답을 기다린다.
        StartCoroutine(RequestCalculation(operation, symbol, number1, number2));
    }

    private IEnumerator RequestCalculation(string operation, string symbol, int number1, int number2)
    {
        // 기다리는 동안 버튼을 막아, 늦게 온 이전 답이 새 답을 덮지 않게 한다.
        SetButtonsInteractable(false);
        _resultText.text = "계산 중...";

        // 연산 이름은 경로에, 두 수는 쿼리 매개변수로 붙여 GET 요청을 보낸다.
        string url = $"{_baseUrl}/calculate/{operation}?number1={number1}&number2={number2}";
        using UnityWebRequest request = UnityWebRequest.Get(url);
        yield return request.SendWebRequest();

        // 답이 왔으니 버튼을 다시 누를 수 있게 한다.
        SetButtonsInteractable(true);

        // 실패했으면 이유를 보여 주고 끝낸다.
        if (request.result != UnityWebRequest.Result.Success)
        {
            _resultText.text = ToFailMessage(request);
            yield break;
        }

        // 받은 JSON에서 결과 숫자를 꺼내 식과 함께 보여 준다.
        CalcResponse response = JsonUtility.FromJson<CalcResponse>(request.downloadHandler.text);
        _resultText.text = $"{number1} {symbol} {number2} = {response.result}";
    }

    private void SetButtonsInteractable(bool interactable)
    {
        // 네 버튼을 함께 켜거나 끈다.
        _addButton.interactable = interactable;
        _subButton.interactable = interactable;
        _mulButton.interactable = interactable;
        _divButton.interactable = interactable;
    }

    private static string ToFailMessage(UnityWebRequest request)
    {
        // 0으로 나누면 서버가 400과 함께 이유를 보내므로 그 이유를 그대로 쓴다.
        if (request.responseCode == 400)
        {
            return JsonUtility.FromJson<ErrorResponse>(request.downloadHandler.text).detail;
        }

        // 서버가 꺼져 있는 등 다른 실패는 Unity가 알려 준 이유를 쓴다.
        return $"계산하지 못했습니다: {request.error}";
    }

    // 서버의 성공 응답 {"result": 3.5}와 같은 모양. JsonUtility는 필드 이름으로 JSON 키를 맞추므로 이름을 바꾸면 안 된다.
    [Serializable]
    private class CalcResponse
    {
        public double result;
    }

    // 서버의 실패 응답 {"detail": "0으로 나눌 수 없습니다."}와 같은 모양.
    [Serializable]
    private class ErrorResponse
    {
        public string detail;
    }
}
