using System;

// 오늘 돌린 횟수와 마지막으로 돌린 날짜를 가진 룰렛 엔티티. 규칙은 오늘 날짜를 인자로 받는다.
public class Roulette : IReadOnlyRoulette
{
    public int DailySpinCount { get; }

    public int SpinCount { get; private set; }

    public DateTime? LastSpinDate { get; private set; }

    public Roulette(int dailySpinCount, int spinCount = 0, DateTime? lastSpinDate = null)
    {
        // 하루 횟수가 1보다 작으면 돌릴 수 없는 룰렛이 되므로 막는다.
        if (dailySpinCount < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(dailySpinCount), dailySpinCount, "하루 횟수는 1 이상이어야 합니다.");
        }

        // 저장된 횟수가 0부터 하루 횟수까지가 아니면 허용 범위를 적어 알린다.
        if (spinCount < 0 || spinCount > dailySpinCount)
        {
            throw new ArgumentOutOfRangeException(nameof(spinCount), spinCount, $"돌린 횟수는 0부터 {dailySpinCount}까지여야 합니다.");
        }

        // 받은 값을 들고, 날짜는 시각을 버려 날짜만 남긴다.
        DailySpinCount = dailySpinCount;
        SpinCount = spinCount;
        LastSpinDate = lastSpinDate?.Date;
    }

    public int GetTodaySpinCount(DateTime today)
    {
        // 마지막으로 돌린 날이 오늘이면 저장된 횟수, 다른 날(과거·미래)이면 오늘은 아직 0회다.
        return LastSpinDate == today.Date ? SpinCount : 0;
    }

    public int GetRemainingCount(DateTime today)
    {
        // 하루 횟수에서 오늘 돌린 횟수를 뺀다.
        return DailySpinCount - GetTodaySpinCount(today);
    }

    public bool CanSpin(DateTime today)
    {
        // 오늘 남은 횟수가 한 번이라도 있으면 돌릴 수 있다.
        return GetRemainingCount(today) > 0;
    }

    public bool TrySpin(DateTime today)
    {
        // 오늘 남은 횟수가 없으면 아무것도 바꾸지 않고 거부한다.
        if (!CanSpin(today))
        {
            return false;
        }

        // 오늘 돌린 횟수에 한 번을 더하고, 마지막으로 돌린 날짜를 오늘(시각은 버린다)로 바꾼다.
        SpinCount = GetTodaySpinCount(today) + 1;
        LastSpinDate = today.Date;
        return true;
    }
}
