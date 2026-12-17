using Cysharp.Threading.Tasks;
using UnityEngine;

// 게임 서버의 /auth API로 가입과 로그인을 하는 인증 서비스.
public class ServerAuthService : IAuthService
{
    public async UniTask<AuthResult> Register(Account account)
    {
        // 이메일과 비밀번호를 JSON으로 만들어 가입 API에 보낸다.
        string json = JsonUtility.ToJson(new AccountRequest(account.Email, account.Password));
        ServerResponse response = await ServerApi.PostAsync("/auth/register", json);

        // 가입이 400이면 이미 가입한 이메일이다.
        if (response.StatusCode == 400)
        {
            return AuthResult.Fail(AuthFailReason.EmailAlreadyExists);
        }

        // 서버에 닿지 못했거나 그 밖의 이유로 실패했다.
        if (!response.IsSuccess)
        {
            return AuthResult.Fail(AuthFailReason.ServerError);
        }

        // 가입한 계정으로 바로 로그인까지 한다.
        return await LogIn(account);
    }

    public async UniTask<AuthResult> LogIn(Account account)
    {
        // 이메일과 비밀번호를 JSON으로 만들어 로그인 API에 보낸다.
        string json = JsonUtility.ToJson(new AccountRequest(account.Email, account.Password));
        ServerResponse response = await ServerApi.PostAsync("/auth/login", json);

        // 로그인이 401이면 비밀번호가 틀린 것이다. 유스케이스가 가입을 먼저 해 보므로 이메일은 이미 있다.
        if (response.StatusCode == 401)
        {
            return AuthResult.Fail(AuthFailReason.WrongPassword);
        }

        // 서버에 닿지 못했거나 그 밖의 이유로 실패했다.
        if (!response.IsSuccess)
        {
            return AuthResult.Fail(AuthFailReason.ServerError);
        }

        // 응답에 이메일이나 토큰이 없으면 진행 데이터를 주고받을 수 없으므로 서버 오류로 다룬다.
        LoginResponse login = JsonUtility.FromJson<LoginResponse>(response.Body);
        if (login == null || string.IsNullOrEmpty(login.email) || string.IsNullOrEmpty(login.access_token))
        {
            return AuthResult.Fail(AuthFailReason.ServerError);
        }

        // 서버가 준 이메일과 토큰을 담아 로그인 성공을 알린다.
        return AuthResult.Success(login.email, login.access_token);
    }

    public void LogOut()
    {
        // 로그인한 이메일과 토큰은 AccountManager가 비운다. 서버에 알릴 것은 아직 없다.
    }
}
