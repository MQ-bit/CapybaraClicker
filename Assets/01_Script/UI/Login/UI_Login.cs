using System;
using System.Collections;
using Cysharp.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// 로그인 화면에서 이메일·비밀번호 입력과 로그인 버튼을 받고, 성공하면 로딩 화면을 보이며 GameScene을 여는 UI 클래스.
public class UI_Login : MonoBehaviour
{
    private const string GameSceneName = "GameScene";

    // Unity는 장면 불러오기를 0.9까지 진행한 뒤 활성화하므로 이 값으로 나눠 0~1로 맞춘다.
    private const float LoadProgressMax = 0.9f;

    // 서버에 닿지 못했을 때 다시 보내는 최대 횟수와, 첫 재시도 전에 쉬는 시간(초).
    private const int MaxRetryCount = 3;
    private const float FirstRetryDelaySeconds = 1f;

    [SerializeField] private TMP_InputField _emailInput;
    [SerializeField] private TMP_InputField _passwordInput;
    [SerializeField] private TextMeshProUGUI _messageText;
    [SerializeField] private Button _loginButton;

    [SerializeField] private GameObject _loginPanel;
    [SerializeField] private CanvasGroup _loginPanelGroup;
    [SerializeField] private GameObject _loadingPanel;
    [SerializeField] private Slider _progressSlider;
    [SerializeField] private TextMeshProUGUI _progressText;

    [SerializeField] private UI_RestartPopup _restartPopup;

    private readonly ISpecification<string> _emailSpecification = new EmailSpecification();
    private readonly ISpecification<string> _passwordSpecification = new PasswordSpecification();
    private readonly LogInOrRegisterUseCase _logInOrRegisterUseCase = new LogInOrRegisterUseCase();

    private bool _isLoading;

    private void Start()
    {
        // 처음에는 안내 글을 비워 둔다.
        _messageText.text = string.Empty;

        // 로그인 화면을 보이고 로딩 화면은 숨긴다.
        _loginPanel.SetActive(true);
        _loadingPanel.SetActive(false);

        // 로그인 버튼 클릭을 받을 함수를 연결한다.
        _loginButton.onClick.AddListener(OnLoginButtonClicked);

        // 두 칸에 글자를 칠 때마다 검사하도록 연결한다.
        _emailInput.onValueChanged.AddListener(OnInputChanged);
        _passwordInput.onValueChanged.AddListener(OnInputChanged);

        // 시작할 때 지금 글자로 안내 글과 버튼을 한 번 맞춘다.
        RefreshValidation();
    }

    private void OnDestroy()
    {
        // 로그인 버튼이 남아 있으면 클릭 연결을 끊는다.
        if (_loginButton != null)
        {
            _loginButton.onClick.RemoveListener(OnLoginButtonClicked);
        }

        // 이메일 칸이 남아 있으면 글자 변경 연결을 끊는다.
        if (_emailInput != null)
        {
            _emailInput.onValueChanged.RemoveListener(OnInputChanged);
        }

        // 비밀번호 칸이 남아 있으면 글자 변경 연결을 끊는다.
        if (_passwordInput != null)
        {
            _passwordInput.onValueChanged.RemoveListener(OnInputChanged);
        }
    }

    private void OnInputChanged(string value)
    {
        // 어느 칸이 바뀌든 두 칸을 다시 검사한다.
        RefreshValidation();
    }

    private void RefreshValidation()
    {
        // 두 칸의 지금 글자를 읽는다.
        string email = _emailInput.text;
        string password = _passwordInput.text;

        // 글자를 친 칸만 명세에 물어 틀린 곳의 안내문을 고른다(이메일을 먼저 본다).
        if (!string.IsNullOrEmpty(email) && !_emailSpecification.IsSatisfiedBy(email))
        {
            _messageText.text = _emailSpecification.ErrorMessage;
        }
        else if (!string.IsNullOrEmpty(password) && !_passwordSpecification.IsSatisfiedBy(password))
        {
            _messageText.text = _passwordSpecification.ErrorMessage;
        }
        else
        {
            _messageText.text = string.Empty;
        }

        // 불러오는 중이 아니고 유스케이스가 할 수 있다고 할 때만 버튼을 누를 수 있게 한다.
        _loginButton.interactable = !_isLoading && _logInOrRegisterUseCase.CanExecute(email, password);
    }

    // onClick은 void 함수만 받으므로 async void는 이 버튼 입구에서만 쓴다.
    private async void OnLoginButtonClicked()
    {
        // 이미 답을 기다리거나 GameScene을 불러오는 중이면 다시 하지 않는다.
        if (_isLoading)
        {
            return;
        }

        // 두 칸이 명세를 지키지 않으면 하지 않는다.
        if (!_logInOrRegisterUseCase.CanExecute(_emailInput.text, _passwordInput.text))
        {
            return;
        }

        // 답을 기다리는 동안 로그인 패널의 버튼과 입력 칸을 모두 막는다.
        SetLoading(true);

        // 두 칸의 글자로 가입 또는 로그인을 하고 답을 기다린다. 서버에 닿지 못했을 때만 다시 보낸다.
        string email = _emailInput.text;
        string password = _passwordInput.text;
        AuthResult result = null;
        bool isReached = await RetryAsync(async () =>
        {
            result = await _logInOrRegisterUseCase.Execute(email, password);
            return result.FailReason != AuthFailReason.ServerError;
        });

        // 기다리는 사이 Play를 멈추거나 씬이 바뀌어 화면이 사라졌으면 더 하지 않는다.
        if (this == null)
        {
            return;
        }

        // 끝내 서버에 닿지 못했으면 게임을 다시 시작하라고 안내한다.
        if (!isReached)
        {
            _restartPopup.Open();
            return;
        }

        // 비밀번호가 틀린 것처럼 서버가 거절했으면 입력을 풀고 이유를 안내 글에 보여 준다.
        if (!result.IsSuccess)
        {
            SetLoading(false);
            _messageText.text = ToFailMessage(result.FailReason);
            return;
        }

        // 성공하면 안내 글과 Console에 로그인한 이메일을 남긴다.
        string message = $"로그인 성공! {AccountManager.Instance.Email}";
        _messageText.text = message;
        Debug.Log(message);

        // GameScene의 두 매니저가 Awake에서 바로 잔액과 레벨을 읽으므로, 씬을 열기 전에 진행 데이터를 받는다.
        bool isLoaded = await RetryAsync(TryLoadPlayerDataAsync);

        // 기다리는 사이 Play를 멈추거나 씬이 바뀌어 화면이 사라졌으면 더 하지 않는다.
        if (this == null)
        {
            return;
        }

        // 끝내 받지 못했으면 GameScene을 열지 않고 게임을 다시 시작하라고 안내한다.
        if (!isLoaded)
        {
            _restartPopup.Open();
            return;
        }

        // 로딩 화면을 보이며 GameScene을 불러온다.
        StartCoroutine(LoadGameSceneRoutine());
    }

    private void SetLoading(bool isLoading)
    {
        // 답을 기다리는 동안에는 로그인 패널의 버튼과 입력 칸을 한꺼번에 막는다.
        _isLoading = isLoading;
        _loginPanelGroup.interactable = !isLoading;

        // 로그인 버튼은 입력 검사 결과까지 함께 맞춘다.
        RefreshValidation();
    }

    // 한 번 해 보고 실패하면 잠시 쉬었다가 최대 MaxRetryCount번 다시 한다. 끝내 실패했거나 화면이 사라졌으면 false다.
    private async UniTask<bool> RetryAsync(Func<UniTask<bool>> tryOnce)
    {
        for (int retryCount = 0; ; retryCount++)
        {
            // 해 보고 성공하면 끝낸다.
            if (await tryOnce())
            {
                return true;
            }

            // 다시 할 횟수를 다 썼거나 기다리는 사이 화면이 사라졌으면 그만둔다.
            if (retryCount == MaxRetryCount || this == null)
            {
                return false;
            }

            // 다시 시도한다는 것을 안내 글에 보인다.
            _messageText.text = $"서버에 다시 연결하는 중입니다. ({retryCount + 1}/{MaxRetryCount})";

            // 1초, 2초, 4초처럼 갈수록 길게 쉰다. 몰려서 실패한 서버에 모두가 같은 간격으로 다시 보내면 계속 몰리기 때문이다.
            float delaySeconds = FirstRetryDelaySeconds * Mathf.Pow(2f, retryCount);
            await UniTask.Delay(TimeSpan.FromSeconds(delaySeconds));

            // 쉬는 사이 화면이 사라졌으면 그만둔다.
            if (this == null)
            {
                return false;
            }
        }
    }

    private static async UniTask<bool> TryLoadPlayerDataAsync()
    {
        // 진행 데이터를 받아 보고, 받지 못하면 이유를 Console에 남긴다.
        try
        {
            await PlayerDataManager.Instance.LoadAsync();
            return true;
        }
        catch (InvalidOperationException exception)
        {
            Debug.LogWarning(exception.Message);
            return false;
        }
    }

    private IEnumerator LoadGameSceneRoutine()
    {
        // 불러오는 중임을 표시하고 버튼을 막아 두 번 불러오지 않게 한다.
        _isLoading = true;
        _loginButton.interactable = false;

        // 로그인 화면을 끄고 로딩 화면을 켠다.
        _loginPanel.SetActive(false);
        _loadingPanel.SetActive(true);

        // 진행률을 0으로 맞춘다.
        SetProgress(0f);

        // GameScene을 비동기로 불러오기 시작한다.
        AsyncOperation operation = SceneManager.LoadSceneAsync(GameSceneName);

        // 다 불러올 때까지 매 프레임 진행률을 그린다.
        while (!operation.isDone)
        {
            SetProgress(Mathf.Clamp01(operation.progress / LoadProgressMax));
            yield return null;
        }
    }

    private void SetProgress(float progress)
    {
        // 슬라이더와 「72%」 같은 글자에 진행률을 그린다.
        _progressSlider.value = progress;
        _progressText.text = $"{Mathf.RoundToInt(progress * 100f)}%";
    }

    private static string ToFailMessage(AuthFailReason? reason)
    {
        // 실패 이유마다 화면에 보일 한국어 글을 고른다.
        switch (reason)
        {
            case AuthFailReason.EmailAlreadyExists:
                return "이미 가입된 이메일입니다.";
            case AuthFailReason.AccountNotFound:
                return "가입되지 않은 계정입니다.";
            case AuthFailReason.WrongPassword:
                return "비밀번호가 맞지 않습니다.";
            default:
                return "로그인에 실패했습니다.";
        }
    }
}
