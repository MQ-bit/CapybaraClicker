using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// 두 입력칸의 정수를 서버의 사칙연산 API로 보내고, 서버가 계산한 결과를 글자로 보여 주는 계산기 UI 클래스.
public class UI_Calculate : MonoBehaviour
{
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

    // onClick은 void 함수만 받으므로 async void는 이 버튼 입구에서만 쓴다.
    private async void Calculate(string operation, string symbol)
    {
        // 두 칸이 정수가 아니면 서버에 보내지 않고 안내한다.
        if (!int.TryParse(_number1Input.text, out int number1) || !int.TryParse(_number2Input.text, out int number2))
        {
            _resultText.text = "정수 두 개를 입력하세요.";
            return;
        }

        // 기다리는 동안 버튼을 막아, 늦게 온 이전 답이 새 답을 덮지 않게 한다.
        SetButtonsInteractable(false);
        _resultText.text = "계산 중...";

        // 연산 이름은 경로에, 두 수는 쿼리 매개변수로 넣어 ServerApi로 요청한다.
        Dictionary<string, string> parameters = new Dictionary<string, string>
        {
            { "number1", number1.ToString() },
            { "number2", number2.ToString() }
        };
        ServerResponse response = await ServerApi.GetAsync($"/calculate/{operation}", parameters);

        // 코루틴과 달리 async는 오브젝트가 사라져도 멈추지 않으므로, 그사이 계산기가 사라졌으면 화면을 건드리지 않는다.
        if (this == null)
        {
            return;
        }

        // 답이 왔으니 버튼을 다시 누를 수 있게 한다.
        SetButtonsInteractable(true);

        // 실패했으면 이유를 보여 주고 끝낸다.
        if (!response.IsSuccess)
        {
            _resultText.text = ToFailMessage(response);
            return;
        }

        // JSON 글자를 CalculateResult 객체로 바꾼다.
        CalculateResult calculateResult = JsonUtility.FromJson<CalculateResult>(response.Body);

        // 객체의 필드로 값을 꺼내 식과 함께 보여 준다.
        _resultText.text = $"{number1} {symbol} {number2} = {calculateResult.result}";
    }

    private void SetButtonsInteractable(bool interactable)
    {
        // 네 버튼을 함께 켜거나 끈다.
        _addButton.interactable = interactable;
        _subButton.interactable = interactable;
        _mulButton.interactable = interactable;
        _divButton.interactable = interactable;
    }

    private static string ToFailMessage(ServerResponse response)
    {
        // 0으로 나누면 서버가 400과 함께 이유를 보내므로 그 이유를 그대로 쓴다.
        if (response.StatusCode == 400)
        {
            return JsonUtility.FromJson<ErrorResponse>(response.Body).detail;
        }

        // 서버에 닿지 못하면 상태 코드가 0이다.
        if (response.StatusCode == 0)
        {
            return "서버에 연결하지 못했습니다.";
        }

        return $"계산하지 못했습니다: {response.StatusCode}";
    }

    // 서버의 실패 응답 {"detail": "0으로 나눌 수 없습니다."}와 같은 모양.
    [Serializable]
    private class ErrorResponse
    {
        public string detail;
    }
}
