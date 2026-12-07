using System;
using System.Globalization;
using UnityEngine;

// 계정 이메일별로 재화 잔액을 PlayerPrefs에 문자열로 저장하고 읽는 일반 클래스.
public class PlayerPrefsCurrencyRepository : ICurrencyRepository
{
    private const string KeyPrefix = "Currency_";

    // 모든 키 앞에 붙여 계정마다 저장 자리를 나누는 이메일.
    private readonly string _email;

    public PlayerPrefsCurrencyRepository(string email)
    {
        // 이메일이 없으면 계정을 나눌 수 없다.
        if (string.IsNullOrEmpty(email))
        {
            throw new ArgumentException("이메일이 비어 있습니다.", nameof(email));
        }

        // 키에 붙일 이메일을 기억한다.
        _email = email;
    }

    public Currency Load(CurrencyType type)
    {
        // 재화 종류의 키와, 실패할 때 돌려줄 그 종류의 0을 만든다.
        string key = GetKey(type);
        Currency zero = new Currency(type, 0);

        // 저장된 값이 없으면 0을 돌려준다.
        if (!PlayerPrefs.HasKey(key))
        {
            return zero;
        }

        // 문자열을 숫자로 읽고, 읽히지 않으면 0을 돌려준다.
        string saved = PlayerPrefs.GetString(key, string.Empty);
        if (!double.TryParse(saved, NumberStyles.Float, CultureInfo.InvariantCulture, out double amount))
        {
            return zero;
        }

        // 음수·NaN·무한대처럼 Currency가 거절하는 값이면 0을 돌려준다. 규칙은 Currency 생성자 한 곳에 둔다.
        try
        {
            return new Currency(type, amount);
        }
        catch (ArgumentOutOfRangeException)
        {
            return zero;
        }
    }

    public void Save(Currency balance)
    {
        // 재화 종류의 키를 만든다.
        string key = GetKey(balance.Type);

        // double을 손실 없이 되읽을 수 있게 문화권과 무관한 문자열("R")로 바꿔 저장한다.
        PlayerPrefs.SetString(key, balance.Amount.ToString("R", CultureInfo.InvariantCulture));

        // 디스크에 바로 기록한다.
        PlayerPrefs.Save();
    }

    // 계정과 재화 종류마다 다른 PlayerPrefs 키({이메일}_Currency_{종류})를 만드는 유일한 곳.
    private string GetKey(CurrencyType type)
    {
        return _email + "_" + KeyPrefix + type;
    }
}