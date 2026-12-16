using System.Collections.Generic;

// 진행 데이터를 PlayerData 하나에 담아 두고, 재화와 업그레이드 두 매니저가 함께 쓰는 저장소.
public class ServerPlayerDataRepository : ICurrencyRepository, IUpgradeRepository
{
    private PlayerData _data = new PlayerData();

    public Currency Load(CurrencyType type)
    {
        // 저장한 적이 없는 재화는 0부터 시작한다.
        return new Currency(type, _data.currencies.GetValueOrDefault(type));
    }

    public void Save(Currency balance)
    {
        // 잔액을 그 재화 종류 자리에 덮어쓴다.
        _data.currencies[balance.Type] = balance.Amount;
    }

    public int LoadLevel(UpgradeType type)
    {
        // 처음 구매하는 종류는 0레벨부터 시작한다.
        return _data.upgrades.GetValueOrDefault(type);
    }

    public void SaveLevel(UpgradeType type, int level)
    {
        // 레벨을 그 업그레이드 종류 자리에 덮어쓴다.
        _data.upgrades[type] = level;
    }
}
