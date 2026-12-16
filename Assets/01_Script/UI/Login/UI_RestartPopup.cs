using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// 서버에 끝내 닿지 못했을 때 게임을 다시 시작하라고 안내하고, 버튼을 누르면 로그인 화면부터 다시 여는 팝업.
public class UI_RestartPopup : MonoBehaviour
{
    private const string LoginSceneName = "LoginScene";

    [SerializeField] private Button _restartButton;

    private void Start()
    {
        // 다시 시작 버튼 클릭을 받을 함수를 연결한다.
        _restartButton.onClick.AddListener(OnRestartButtonClicked);
    }

    private void OnDestroy()
    {
        // 버튼이 남아 있으면 클릭 연결을 끊는다.
        if (_restartButton != null)
        {
            _restartButton.onClick.RemoveListener(OnRestartButtonClicked);
        }
    }

    public void Open()
    {
        // 팝업을 켠다. 화면 전체를 덮는 배경이 뒤의 클릭을 막는다.
        gameObject.SetActive(true);
    }

    private void OnRestartButtonClicked()
    {
        // 두 번 눌러 씬을 두 번 불러오지 않게 버튼을 막는다.
        _restartButton.interactable = false;

        // 로그인까지 됐다가 데이터를 못 받은 경우를 위해 로그인 상태를 비운다.
        AccountManager.Instance.LogOut();

        // 첫 화면인 LoginScene을 다시 연다. 씬을 넘어 남는 매니저는 새로 생긴 쪽이 스스로 사라진다.
        SceneManager.LoadScene(LoginSceneName);
    }
}
