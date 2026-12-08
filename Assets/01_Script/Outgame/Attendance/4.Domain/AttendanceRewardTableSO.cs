using System;
using System.Collections.Generic;
using UnityEngine;

// 7칸 출석 보상 목록을 들고 있는 기획 값 표 ScriptableObject.
[CreateAssetMenu(fileName = "AttendanceRewardTable", menuName = "CapybaraClicker/Attendance Reward Table")]
public class AttendanceRewardTableSO : ScriptableObject
{
    [SerializeField] private List<AttendanceReward> _rewards = new List<AttendanceReward>();

    public IReadOnlyList<AttendanceReward> Rewards => _rewards;

    // day(1~7)칸의 보상.
    public Currency GetReward(int day)
    {
        // 일차가 1부터 한 바퀴의 칸 수(7)까지가 아니면 허용 범위를 적어 알린다.
        if (day < 1 || day > Attendance.DayCount)
        {
            throw new ArgumentOutOfRangeException(nameof(day), day, $"일차는 1~{Attendance.DayCount}이어야 합니다.");
        }

        // 일차의 보상 줄을 찾아 재화 값으로 바꾼다.
        AttendanceReward reward = _rewards[day - 1];
        return new Currency(reward.Type, reward.Amount);
    }

    // 틀린 점을 모두 모아 돌려준다. 비어 있으면 통과다.
    public static IReadOnlyList<string> Validate(AttendanceRewardTableSO table)
    {
        // 틀린 점을 모아 둘 목록을 만든다.
        List<string> errors = new List<string>();

        // 표가 연결되지 않았으면 더 볼 것이 없다.
        if (table == null)
        {
            errors.Add("보상 표(AttendanceRewardTableSO)가 연결되지 않았습니다.");
            return errors;
        }

        // 항목 수가 한 바퀴의 칸 수(7)가 아니면 알린다.
        List<AttendanceReward> rewards = table._rewards;
        if (rewards.Count != Attendance.DayCount)
        {
            errors.Add($"항목 수가 {Attendance.DayCount}이어야 합니다(현재 {rewards.Count}개).");
        }

        // 칸마다 수량과 종류를 검사한다.
        for (int i = 0; i < rewards.Count; i++)
        {
            AddRewardErrors(errors, i + 1, rewards[i]);
        }

        // 모은 목록을 돌려준다. 비어 있으면 통과다.
        return errors;
    }

    private static void AddRewardErrors(List<string> errors, int day, AttendanceReward reward)
    {
        // 수량이 0보다 큰지 본다. NaN도 0보다 크지 않은 것으로 본다.
        if (!(reward.Amount > 0))
        {
            errors.Add($"{day}일차: 수량은 0보다 커야 합니다(현재 {reward.Amount}).");
        }

        // 종류가 골드나 젬이 아니면 알린다.
        if (reward.Type != CurrencyType.Gold && reward.Type != CurrencyType.Gem)
        {
            errors.Add($"{day}일차: 보상 종류는 골드나 젬이어야 합니다(현재 {reward.Type}).");
        }
    }
}
