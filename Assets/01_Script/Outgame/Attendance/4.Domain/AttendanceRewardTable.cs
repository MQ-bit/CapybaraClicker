using System;
using System.Collections.Generic;
using System.Globalization;
using CsvHelper;

// 서버가 준 출석 보상 CSV(day,type,amount)를 읽어 7칸 보상을 들고 있는 기획 값 표 클래스.
public class AttendanceRewardTable
{
    private const string DayColumn = "day";
    private const string TypeColumn = "type";
    private const string AmountColumn = "amount";

    private readonly Currency[] _rewards;

    private AttendanceRewardTable(Currency[] rewards)
    {
        _rewards = rewards;
    }

    // day(1~7)칸의 보상.
    public Currency GetReward(int day)
    {
        // 일차가 1부터 한 바퀴의 칸 수(7)까지가 아니면 허용 범위를 적어 알린다.
        if (day < 1 || day > Attendance.DayCount)
        {
            throw new ArgumentOutOfRangeException(nameof(day), day, $"일차는 1~{Attendance.DayCount}이어야 합니다.");
        }

        // 일차의 보상을 돌려준다.
        return _rewards[day - 1];
    }

    // CSV 글자를 읽어 표를 만든다. 틀린 점이 있으면 모두 모아 FormatException으로 알린다.
    public static AttendanceRewardTable Parse(string csv)
    {
        // 틀린 점을 모을 목록과, 일차마다 채울 보상 칸과 나온 일차 표시를 만든다.
        List<string> errors = new List<string>();
        Currency[] rewards = new Currency[Attendance.DayCount];
        bool[] seenDays = new bool[Attendance.DayCount];

        // 엑셀이 CSV 앞에 붙이는 BOM을 떼고 읽는다. 클래스 자동 매핑은 IL2CPP에서 깨질 수 있어 칸 글자만 꺼내 쓴다.
        using (CsvReader reader = CsvReader.FromText((csv ?? string.Empty).TrimStart('﻿')))
        {
            // 첫 줄의 칸 이름에서 day, type, amount가 몇 번째 칸인지 찾는다. 하나라도 없으면 더 읽을 수 없다.
            if (!reader.TryGetFieldIndex(DayColumn, out int dayIndex)
                || !reader.TryGetFieldIndex(TypeColumn, out int typeIndex)
                || !reader.TryGetFieldIndex(AmountColumn, out int amountIndex))
            {
                throw new FormatException($"첫 줄에 {DayColumn},{TypeColumn},{AmountColumn} 칸 이름이 모두 있어야 합니다.");
            }

            // 둘째 줄부터 한 줄씩 보상 한 칸으로 읽는다. 칸이 모자란 줄은 빈 글자가 오므로 먼저 걸러 낸다.
            int lastIndex = Math.Max(dayIndex, Math.Max(typeIndex, amountIndex));
            while (reader.Read())
            {
                if (reader.FieldCount <= lastIndex)
                {
                    errors.Add($"데이터 {reader.RowNumber}번째 줄: 칸이 모자랍니다.");
                    continue;
                }

                AddRow(errors, rewards, seenDays, reader.RowNumber, reader.GetString(dayIndex).Trim(), reader.GetString(typeIndex).Trim(), reader.GetString(amountIndex).Trim());
            }
        }

        // 한 번도 나오지 않은 일차를 알린다.
        for (int i = 0; i < seenDays.Length; i++)
        {
            if (!seenDays[i])
            {
                errors.Add($"{i + 1}일차 줄이 없습니다.");
            }
        }

        // 틀린 점이 하나라도 있으면 모두 적어 알리고, 없으면 표를 만든다.
        if (errors.Count > 0)
        {
            throw new FormatException("출석 보상 표가 규칙에 맞지 않습니다.\n" + string.Join("\n", errors));
        }

        return new AttendanceRewardTable(rewards);
    }

    private static void AddRow(List<string> errors, Currency[] rewards, bool[] seenDays, long row, string dayText, string typeText, string amountText)
    {
        // 일차가 1~7의 정수가 아니면 어느 칸인지 알 수 없어 이 줄은 넘어간다.
        if (!int.TryParse(dayText, NumberStyles.Integer, CultureInfo.InvariantCulture, out int day) || day < 1 || day > Attendance.DayCount)
        {
            errors.Add($"데이터 {row}번째 줄: 일차는 1~{Attendance.DayCount}이어야 합니다(현재 {dayText}).");
            return;
        }

        // 같은 일차가 두 번 나오면 어느 값을 쓸지 정할 수 없다.
        if (seenDays[day - 1])
        {
            errors.Add($"{day}일차 줄이 두 번 나옵니다.");
            return;
        }

        seenDays[day - 1] = true;

        // 종류는 Gold나 Gem 글자만 받는다. 숫자 글자(예: 0)도 enum으로 읽히므로 이름으로만 비교한다.
        bool isTypeValid = TryParseType(typeText, out CurrencyType type);
        if (!isTypeValid)
        {
            errors.Add($"{day}일차: 보상 종류는 Gold나 Gem이어야 합니다(현재 {typeText}).");
        }

        // 수량은 0보다 큰 유한한 숫자여야 한다. NaN은 0보다 크지 않은 것으로 걸러진다.
        bool isAmountValid = double.TryParse(amountText, NumberStyles.Float, CultureInfo.InvariantCulture, out double amount)
            && amount > 0
            && !double.IsInfinity(amount);
        if (!isAmountValid)
        {
            errors.Add($"{day}일차: 수량은 0보다 큰 숫자여야 합니다(현재 {amountText}).");
        }

        // 둘 다 맞으면 그 일차 칸에 보상을 넣는다.
        if (isTypeValid && isAmountValid)
        {
            rewards[day - 1] = new Currency(type, amount);
        }
    }

    private static bool TryParseType(string text, out CurrencyType type)
    {
        // 글자에 맞는 재화 종류를 고른다.
        switch (text)
        {
            case "Gold":
                type = CurrencyType.Gold;
                return true;
            case "Gem":
                type = CurrencyType.Gem;
                return true;
            default:
                type = default;
                return false;
        }
    }
}
