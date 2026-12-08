using System;
using UnityEngine;

// 출석 보상 한 줄의 기획 값(종류와 수량). Inspector에서 넣고 코드에서는 읽기만 한다.
[Serializable]
public class AttendanceReward
{
    [SerializeField] private CurrencyType _type;
    [SerializeField] private double _amount;

    public CurrencyType Type => _type;

    public double Amount => _amount;
}
