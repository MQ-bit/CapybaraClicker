using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using Newtonsoft.Json;
using UnityEngine;

// 진행 데이터를 PlayerData 하나에 담아 두고, 재화와 업그레이드 두 매니저가 함께 쓰는 저장소.
public class ServerPlayerDataRepository : ICurrencyRepository, IUpgradeRepository
{
    private PlayerData _data = new PlayerData();

    // 서버가 이 토큰의 주인 계정 데이터만 읽고 쓰므로, 요청마다 함께 보낸다.
    private readonly string _accessToken;

    // 서버에 아직 보내지 않은 변경이 있는지. 골드처럼 모아서 보내는 값이 바뀌면 켜진다.
    private bool _isDirty;

    // 요청을 겹쳐 보내면 먼저 만든 데이터가 나중에 도착해 새 데이터를 덮을 수 있어, 한 번에 하나만 보낸다.
    private bool _isSending;
    private bool _hasPendingSend;

    public ServerPlayerDataRepository(string accessToken)
    {
        // 로그인한 계정의 토큰을 받아 둔다.
        _accessToken = accessToken;
    }

    public async UniTask LoadAsync()
    {
        // 서버에 저장한 진행 데이터를 읽는다.
        ServerResponse response = await ServerApi.GetAsync("/player", _accessToken);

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

    public void SendIfDirty()
    {
        // 바뀐 값이 없으면 요청을 보내지 않는다.
        if (!_isDirty)
        {
            return;
        }

        // 모아 둔 변경을 응답을 기다리지 않고 보낸다.
        SendAsync().Forget();
    }

    private async UniTask SendAsync()
    {
        // 이미 보내는 중이면, 끝난 뒤 최신 데이터로 한 번 더 보내도록 표시만 한다.
        if (_isSending)
        {
            _hasPendingSend = true;
            return;
        }

        _isSending = true;
        try
        {
            do
            {
                // 지금의 데이터 전체를 보내므로 쌓인 변경 표시를 지운다.
                _hasPendingSend = false;
                _isDirty = false;

                // 진행 데이터 전체를 JSON으로 바꿔 서버에 저장한다.
                string json = JsonConvert.SerializeObject(_data);
                ServerResponse response = await ServerApi.PostAsync("/player", json, _accessToken);

                // 실패하면 Console에 경고를 남기고, 다음 주기에 다시 보내도록 변경 표시를 되돌린다.
                if (!response.IsSuccess)
                {
                    Debug.LogWarning($"진행 데이터를 저장하지 못했습니다. ({response.StatusCode})");
                    _isDirty = true;
                }
            }
            while (_hasPendingSend);
        }
        finally
        {
            // 예외가 나도 다음 저장이 막히지 않게 보내는 중 표시를 푼다.
            _isSending = false;
        }
    }

    public Currency Load(CurrencyType type)
    {
        // 저장한 적이 없는 재화는 0부터 시작한다.
        return new Currency(type, _data.currencies.GetValueOrDefault(type));
    }

    public void Save(Currency balance)
    {
        // 잔액이 그대로면 보낼 것이 없다.
        if (_data.currencies.GetValueOrDefault(balance.Type) == balance.Amount)
        {
            return;
        }

        // 잔액을 그 재화 종류 자리에 덮어쓴다.
        _data.currencies[balance.Type] = balance.Amount;

        // 젬은 업그레이드를 사는 데 쓰여 잃으면 안 되므로 그 프레임에 바로 보낸다. 골드는 다시 모으면 되므로 주기마다 모아서 보낸다.
        if (balance.Type == CurrencyType.Gem)
        {
            SendAsync().Forget();
        }
        else
        {
            _isDirty = true;
        }
    }

    public int LoadLevel(UpgradeType type)
    {
        // 처음 구매하는 종류는 0레벨부터 시작한다.
        return _data.upgrades.GetValueOrDefault(type);
    }

    public void SaveLevel(UpgradeType type, int level)
    {
        // 레벨이 그대로면 보낼 것이 없다.
        if (_data.upgrades.GetValueOrDefault(type) == level)
        {
            return;
        }

        // 레벨을 그 업그레이드 종류 자리에 덮어쓴다.
        _data.upgrades[type] = level;

        // 젬 구매는 젬을 뺀 다음 레벨을 올리므로, 레벨도 바로 보내야 젬만 빠지고 레벨을 잃는 일이 없다.
        SendAsync().Forget();
    }
}
