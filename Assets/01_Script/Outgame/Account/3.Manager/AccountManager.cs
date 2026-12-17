using Cysharp.Threading.Tasks;

// 인증 서비스로 가입과 로그인을 맡기고, 로그인한 계정의 이메일과 토큰을 들고 있는 싱글톤 클래스.
public class AccountManager : SingletonBehaviour<AccountManager>
{
    // 가입과 로그인을 맡는 인증 서비스.
    private IAuthService _authService;

    // 로그인한 계정의 이메일. 로그인 전에는 null이다.
    public string Email { get; private set; }

    // 서버가 로그인 때 발급한 토큰. 누구든 이 토큰으로 그 계정의 요청을 보낼 수 있으므로 Console에 찍지 않는다.
    public string AccessToken { get; private set; }

    // 토큰을 가지고 있는지만 본다. 토큰이 맞는지는 요청을 받은 서버가 확인한다.
    public bool IsLoggedIn => !string.IsNullOrEmpty(AccessToken);

    protected override void Awake()
    {
        // 싱글톤 등록을 먼저 마친다.
        base.Awake();

        // 씬이 바뀌어도 파괴되지 않게 한다.
        DontDestroyOnLoad(gameObject);

        // 인증 서비스를 만든다.
        _authService = new ServerAuthService();
    }

    public async UniTask<AuthResult> LogIn(Account account)
    {
        // 인증 서비스에 로그인을 맡기고 답을 기다린다.
        AuthResult result = await _authService.LogIn(account);

        // 결과의 이메일과 토큰을 들고 있는다. 실패면 둘 다 null이 된다.
        Email = result.Email;
        AccessToken = result.AccessToken;

        // 결과를 그대로 돌려준다.
        return result;
    }

    public async UniTask<AuthResult> Register(Account account)
    {
        // 인증 서비스에 가입을 맡기고 답을 기다린다.
        AuthResult result = await _authService.Register(account);

        // 가입하면 바로 로그인까지 하므로, 결과의 이메일과 토큰을 들고 있는다. 실패면 둘 다 null이 된다.
        Email = result.Email;
        AccessToken = result.AccessToken;

        // 결과를 그대로 돌려준다.
        return result;
    }

    public void LogOut()
    {
        // 인증 서비스에 로그아웃을 맡긴다.
        _authService.LogOut();

        // 들고 있던 이메일과 토큰을 비운다.
        Email = null;
        AccessToken = null;
    }
}
