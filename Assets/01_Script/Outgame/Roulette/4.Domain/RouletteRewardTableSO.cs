using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// 여섯 칸 룰렛 보상과 하루 횟수를 들고 있는 기획 값 표 ScriptableObject.
[CreateAssetMenu(fileName = "RouletteRewardTable", menuName = "CapybaraClicker/Roulette Reward Table")]
public class RouletteRewardTableSO : ScriptableObject
{
    public const int SliceCount = 6;

    [SerializeField] private List<RouletteReward> _rewards = new List<RouletteReward>();
    [SerializeField] private int _dailySpinCount;

    public IReadOnlyList<RouletteReward> Rewards => _rewards;

    public int DailySpinCount => _dailySpinCount;

    // 여섯 줄 가중치의 합.
    public int TotalWeight => _rewards.Sum(reward => reward.Weight);

    // slice(0~5)칸의 보상.
    public Currency GetReward(int slice)
    {
        // 칸이 0부터 칸 수-1(5)까지가 아니면 허용 범위를 적어 알린다.
        if (slice < 0 || slice >= SliceCount)
        {
            throw new ArgumentOutOfRangeException(nameof(slice), slice, $"칸은 0~{SliceCount - 1}이어야 합니다.");
        }

        // 칸의 보상 줄을 찾아 재화 값으로 바꾼다.
        RouletteReward reward = _rewards[slice];
        return new Currency(reward.Type, reward.Amount);
    }

    // 굴린 값(0 이상 TotalWeight 미만)이 떨어지는 칸(0~5).
    public int PickSlice(int roll)
    {
        // 굴린 값이 0부터 가중치 합-1까지가 아니면 허용 범위를 적어 알린다.
        int totalWeight = TotalWeight;
        if (roll < 0 || roll >= totalWeight)
        {
            throw new ArgumentOutOfRangeException(nameof(roll), roll, $"굴린 값은 0~{totalWeight - 1}이어야 합니다.");
        }

        // 앞 칸부터 가중치를 쌓아, 굴린 값이 쌓인 합보다 처음 작아지는 칸을 고른다.
        int cumulative = 0;
        for (int slice = 0; slice < _rewards.Count; slice++)
        {
            cumulative += _rewards[slice].Weight;
            if (roll < cumulative)
            {
                return slice;
            }
        }

        // 범위 검사를 지났으면 위에서 반드시 돌려주므로 여기에 오지 않는다.
        return _rewards.Count - 1;
    }

    // 틀린 점을 모두 모아 돌려준다. 비어 있으면 통과다.
    public static IReadOnlyList<string> Validate(RouletteRewardTableSO table)
    {
        // 틀린 점을 모아 둘 목록을 만든다.
        List<string> errors = new List<string>();

        // 표가 연결되지 않았으면 더 볼 것이 없다.
        if (table == null)
        {
            errors.Add("보상 표(RouletteRewardTableSO)가 연결되지 않았습니다.");
            return errors;
        }

        // 줄 수가 칸 수(6)가 아니면 알린다.
        IReadOnlyList<RouletteReward> rewards = table.Rewards;
        if (rewards.Count != SliceCount)
        {
            errors.Add($"줄 수가 {SliceCount}이어야 합니다(현재 {rewards.Count}개).");
        }

        // 칸마다 수량, 가중치, 종류를 검사한다.
        for (int i = 0; i < rewards.Count; i++)
        {
            AddRewardErrors(errors, i, rewards[i]);
        }

        // 하루 횟수가 1보다 작으면 돌릴 수 없으므로 알린다.
        if (table.DailySpinCount < 1)
        {
            errors.Add($"하루 횟수는 1 이상이어야 합니다(현재 {table.DailySpinCount}).");
        }

        // 모은 목록을 돌려준다. 비어 있으면 통과다.
        return errors;
    }

    private static void AddRewardErrors(List<string> errors, int slice, RouletteReward reward)
    {
        // 수량이 0보다 큰지 본다. NaN도 0보다 크지 않은 것으로 본다.
        if (!(reward.Amount > 0))
        {
            errors.Add($"칸 {slice}: 수량은 0보다 커야 합니다(현재 {reward.Amount}).");
        }

        // 가중치가 1보다 작으면 그 칸이 뽑힐 수 없으므로 알린다.
        if (reward.Weight < 1)
        {
            errors.Add($"칸 {slice}: 가중치는 1 이상이어야 합니다(현재 {reward.Weight}).");
        }

        // 종류가 골드나 젬이 아니면 알린다.
        if (reward.Type != CurrencyType.Gold && reward.Type != CurrencyType.Gem)
        {
            errors.Add($"칸 {slice}: 보상 종류는 골드나 젬이어야 합니다(현재 {reward.Type}).");
        }
    }
}
