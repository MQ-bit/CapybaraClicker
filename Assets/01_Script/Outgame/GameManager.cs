using System;
using UnityEngine;

// 골드·젬과 클릭 파워, 자동 파워 같은 게임 데이터를 관리하는 싱글톤 클래스.
public class GameManager : SingletonBehaviour<GameManager>
{
    // 골드나 젬이 바뀌면 알린다. 누가 듣는지는 모른다.
    public event Action OnCurrencyChanged;

    [SerializeField] private double _clickPower = 1;
    [SerializeField] private double _autoPower = 1;

    // 재화는 바깥에서 메서드로만 바꾼다.
    private double _gold;
    private double _gem;

    // 규칙 1. 매니저는 UI를 모른다.
    public double Gold => _gold;
    public double Gem => _gem;
    public double ClickPower => _clickPower;
    public double AutoPower => _autoPower;

    public void AddGold(double amount)
    {
        // 0 이하면 아무것도 하지 않는다.
        if (amount <= 0)
        {
            return;
        }

        // 골드를 더하고 Console에 출력한다.
        _gold += amount;
        Debug.Log($"골드: {_gold}");

        // 바뀐 것을 알린다.
        OnCurrencyChanged?.Invoke();
    }

    public void AddGem(double amount)
    {
        // 0 이하면 아무것도 하지 않는다.
        if (amount <= 0)
        {
            return;
        }

        // 젬을 더하고 Console에 출력한다.
        _gem += amount;
        Debug.Log($"젬: {_gem}");

        // 바뀐 것을 알린다.
        OnCurrencyChanged?.Invoke();
    }

    public bool TrySpendGold(double amount)
    {
        // 0 이하이거나 가진 골드보다 많으면 쓰지 않는다.
        if (amount <= 0 || _gold < amount)
        {
            return false;
        }

        // 골드를 빼고 바뀐 것을 알린다.
        _gold -= amount;
        OnCurrencyChanged?.Invoke();
        return true;
    }

    public bool TrySpendGem(double amount)
    {
        // 0 이하이거나 가진 젬보다 많으면 쓰지 않는다.
        if (amount <= 0 || _gem < amount)
        {
            return false;
        }

        // 젬을 빼고 바뀐 것을 알린다.
        _gem -= amount;
        OnCurrencyChanged?.Invoke();
        return true;
    }
}
