using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using Newtonsoft.Json;
using UnityEngine;

// 진행 데이터를 PlayerData 하나에 담아 두고, 재화와 업그레이드 두 매니저가 함께 쓰는 저장소.
public class ServerPlayerDataRepository : ICurrencyRepository, IUpgradeRepository
{
    private PlayerData _data = new PlayerData();

    public async UniTask LoadAsync()
    {
        // 서버에 저장한 진행 데이터를 읽는다.
        ServerResponse response = await ServerApi.GetAsync("/player");

        // 불러오기에 실패하면 게임을 시작하지 않는다. 빈 데이터로 시작하면 다음 저장 때 서버의 진행 데이터를 덮어쓴다.
        if (!response.IsSuccess)
        {
            throw new InvalidOperationException($"진행 데이터를 불러오지 못했습니다. ({response.StatusCode})");
        }

        // 받은 JSON을 진행 데이터로 바꾼다. 모르는 재화 이름처럼 읽을 수 없는 내용이면 불러오기 실패와 같이 다룬다.
        try
        {
            _data = JsonConvert.DeserializeObject<PlayerData>(response.Body);
        }
        catch (JsonException exception)
        {
            throw new InvalidOperationException($"진행 데이터를 읽지 못했습니다. ({exception.Message})", exception);
        }
    }

    private async UniTask SendAsync()
    {
        // 진행 데이터 전체를 JSON으로 바꿔 서버에 저장한다.
        string json = JsonConvert.SerializeObject(_data);
        ServerResponse response = await ServerApi.PostAsync("/player", json);

        // 저장에 실패해도 게임은 멈추지 않고 Console에 경고만 남긴다.
        if (!response.IsSuccess)
        {
            Debug.LogWarning($"진행 데이터를 저장하지 못했습니다. ({response.StatusCode})");
        }
    }

    public Currency Load(CurrencyType type)
    {
        // 저장한 적이 없는 재화는 0부터 시작한다.
        return new Currency(type, _data.currencies.GetValueOrDefault(type));
    }

    public void Save(Currency balance)
    {
        // 잔액을 그 재화 종류 자리에 덮어쓴다.
        _data.currencies[balance.Type] = balance.Amount;

        // 응답을 기다리지 않고 서버에 보내, 저장하는 동안에도 클릭이 멈추지 않게 한다.
        SendAsync().Forget();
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

        // 응답을 기다리지 않고 서버에 보낸다.
        SendAsync().Forget();
    }
}
