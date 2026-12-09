using System;
using UnityEngine;

// 룰렛 보상 한 줄의 기획 값(종류, 수량, 가중치). Inspector에서 넣고 코드에서는 읽기만 한다.
[Serializable]
public class RouletteReward
{
    [SerializeField] private CurrencyType _type;
    [SerializeField] private double _amount;
    [SerializeField] private int _weight;

    public CurrencyType Type => _type;

    public double Amount => _amount;

    public int Weight => _weight;
}
