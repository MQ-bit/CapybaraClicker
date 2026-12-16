using System.Collections.Generic;

// 서버와 한 번에 주고받을 진행 데이터. 필드 이름이 JSON 키가 되므로 소문자로 짓는다.
public class PlayerData
{
    public Dictionary<CurrencyType, double> currencies = new Dictionary<CurrencyType, double>();
    public Dictionary<UpgradeType, int> upgrades = new Dictionary<UpgradeType, int>();
}
