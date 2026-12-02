using UnityEngine;

// 골드·젬과 클릭 파워, 자동 파워 같은 게임 데이터를 관리하는 싱글톤 클래스.
public class GameManager : SingletonBehaviour<GameManager>
{
    [SerializeField] private double _clickPower = 1;
    [SerializeField] private double _autoPower = 1;

    // CurrencyType 순서대로 재화 양을 담는다. 바깥에서는 메서드로만 바꾼다.
    private readonly double[] _currencies = new double[System.Enum.GetValues(typeof(CurrencyType)).Length];

    public double Gold => _currencies[(int)CurrencyType.Gold];
    public double Gem => _currencies[(int)CurrencyType.Gem];
    public double ClickPower => _clickPower;
    public double AutoPower => _autoPower;

    public double GetCurrency(CurrencyType type)
    {
        // 해당 재화의 현재 양을 돌려준다.
        return _currencies[(int)type];
    }

    public void AddCurrency(CurrencyType type, double amount)
    {
        // 0 이하면 아무것도 하지 않는다.
        if (amount <= 0)
        {
            return;
        }

        // 재화를 더한다.
        _currencies[(int)type] += amount;

        // 현재 재화를 Console에 출력한다.
        Debug.Log($"{type}: {_currencies[(int)type]}");
    }

    public bool TrySpendCurrency(CurrencyType type, double amount)
    {
        // 0 이하이거나 가진 양보다 많으면 쓰지 않는다.
        if (amount <= 0 || _currencies[(int)type] < amount)
        {
            return false;
        }

        // 재화를 뺀다.
        _currencies[(int)type] -= amount;
        return true;
    }
}