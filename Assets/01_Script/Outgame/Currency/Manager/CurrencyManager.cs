using System;

// 재화 종류별 잔액을 배열 하나에 들고 더하기와 빼기를 맡는 싱글톤 클래스.
public class CurrencyManager : SingletonBehaviour<CurrencyManager>
{
    private readonly double[] _balances = new double[(int)CurrencyType.Count];

    // 잔액이 바뀔 때마다 바뀐 종류를 담아 한 번 호출되는 이벤트.
    public event Action<CurrencyType> OnCurrencyChanged;

    public double Get(CurrencyType type)
    {
        // 해당 종류의 잔액을 돌려준다.
        return _balances[(int)type];
    }

    public void Add(CurrencyType type, double amount)
    {
        // 0 이하면 아무것도 하지 않는다.
        if (amount <= 0)
        {
            return;
        }

        // 해당 종류의 잔액을 더한다.
        _balances[(int)type] += amount;

        // 바뀐 종류를 구독자에게 알린다.
        OnCurrencyChanged?.Invoke(type);
    }

    public bool TrySpend(CurrencyType type, double amount)
    {
        // 0 이하면 뺄 것이 없으므로 실패로 돌려준다.
        if (amount <= 0)
        {
            return false;
        }

        // 잔액이 모자라면 빼지 않고 실패로 돌려준다.
        if (_balances[(int)type] < amount)
        {
            return false;
        }

        // 해당 종류의 잔액을 뺀다.
        _balances[(int)type] -= amount;

        // 바뀐 종류를 구독자에게 알린다.
        OnCurrencyChanged?.Invoke(type);

        return true;
    }
}