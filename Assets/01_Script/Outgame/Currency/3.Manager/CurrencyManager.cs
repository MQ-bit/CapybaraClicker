using System;
using UnityEngine;
using UnityEngine.SceneManagement;

// 재화 종류별 잔액을 Currency 배열 하나에 들고 더하기와 빼기를 맡으며, 로그인한 계정의 저장소에 잔액을 저장하는 싱글톤 클래스.
public class CurrencyManager : SingletonBehaviour<CurrencyManager>
{
    private const string LoginSceneName = "LoginScene";

    private readonly Currency[] _balances = new Currency[(int)CurrencyType.Count];

    // 로그인한 계정의 잔액을 저장하고 불러오는 저장소. 로그인하지 않았으면 null이다.
    private ICurrencyRepository _repository;

    // 잔액이 바뀔 때마다 바뀐 뒤의 잔액을 담아 한 번 호출되는 이벤트.
    public event Action<Currency> OnCurrencyChanged;

    protected override void OnAwake()
    {
        // 로그인한 계정이 없으면(GameScene을 바로 플레이) 경고를 남기고 LoginScene을 연다.
        AccountManager account = AccountManager.Instance;
        if (account == null || !account.IsLoggedIn)
        {
            Debug.LogWarning("로그인한 계정이 없어 LoginScene을 엽니다.");
            SceneManager.LoadScene(LoginSceneName);
        }
        else
        {
            // 로그인할 때 서버에서 받아 둔 진행 데이터 저장소를 쓴다.
            _repository = PlayerDataManager.Instance.CurrencyRepository;
        }

        // 칸마다 저장된 잔액을 넣는다. 저장소가 없으면 씬이 바뀌기 전까지 다른 컴포넌트가 읽을 수 있게 0을 넣는다.
        for (int i = 0; i < _balances.Length; i++)
        {
            CurrencyType type = (CurrencyType)i;
            _balances[i] = _repository != null ? _repository.Load(type) : new Currency(type, 0);
        }
    }

    public Currency Get(CurrencyType type)
    {
        // 해당 종류의 잔액을 돌려준다.
        return _balances[(int)type];
    }

    public void Add(Currency amount)
    {
        // 0이면 아무것도 하지 않는다. 음수는 Currency가 만들어지지 않는다.
        if (amount.IsZero)
        {
            return;
        }

        // 같은 종류의 잔액에 더한다.
        int index = (int)amount.Type;
        _balances[index] += amount;

        // 바뀐 종류의 잔액만 저장한다. 저장소가 없으면(로그인하지 않음) 건너뛴다.
        _repository?.Save(_balances[index]);

        // 바뀐 뒤의 잔액을 구독자에게 알린다.
        OnCurrencyChanged?.Invoke(_balances[index]);
    }

    public bool TrySpend(Currency cost)
    {
        // 0이면 뺄 것이 없으므로 실패로 돌려준다.
        if (cost.IsZero)
        {
            return false;
        }

        // 잔액이 모자라면 빼지 않고 실패로 돌려준다.
        int index = (int)cost.Type;
        if (_balances[index] < cost)
        {
            return false;
        }

        // 같은 종류의 잔액에서 뺀다.
        _balances[index] -= cost;

        // 바뀐 종류의 잔액만 저장한다. 저장소가 없으면(로그인하지 않음) 건너뛴다.
        _repository?.Save(_balances[index]);

        // 바뀐 뒤의 잔액을 구독자에게 알린다.
        OnCurrencyChanged?.Invoke(_balances[index]);

        return true;
    }
}
