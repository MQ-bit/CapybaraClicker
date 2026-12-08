using System;

// 출석 상태 하나(받은 칸 수, 마지막 수령 날짜)와 읽기·수령 규칙을 가진 엔티티. 규칙은 오늘 날짜를 인자로 받는다.
public class Attendance : IReadOnlyAttendance
{
    // 한 바퀴의 칸 수.
    public const int DayCount = 7;

    public int ClaimedCount { get; private set; }

    public DateTime? LastClaimDate { get; private set; }

    public Attendance(int claimedCount = 0, DateTime? lastClaimDate = null)
    {
        // 받은 칸 수는 0부터 한 바퀴의 칸 수(7)까지여야 한다.
        if (claimedCount < 0 || claimedCount > DayCount)
        {
            throw new ArgumentOutOfRangeException(nameof(claimedCount), claimedCount, $"받은 칸 수는 0부터 {DayCount}까지여야 합니다.");
        }

        // 받은 칸 수와 마지막 수령 날짜(시각은 버린다)를 기억한다.
        ClaimedCount = claimedCount;
        LastClaimDate = lastClaimDate?.Date;
    }

    public bool CanClaim(DateTime today)
    {
        // 마지막 수령 날짜가 오늘(시각은 무시)이 아니면 받을 수 있다. 날짜가 없으면 받을 수 있다.
        return LastClaimDate != today.Date;
    }

    public int? GetClaimableDay(DateTime today)
    {
        // 오늘 받을 수 없으면 받을 칸이 없다.
        if (!CanClaim(today))
        {
            return null;
        }

        // 받은 칸 수 % 7 + 1이 오늘 받을 칸이다.
        return ClaimedCount % DayCount + 1;
    }

    public int GetCheckedCount(DateTime today)
    {
        // 7칸을 모두 받았고 오늘 아직 받지 않았으면 새 바퀴라서 체크가 없다.
        if (ClaimedCount == DayCount && CanClaim(today))
        {
            return 0;
        }

        // 그 밖에는 받은 칸 수가 체크로 보일 칸 수다.
        return ClaimedCount;
    }

    public bool TryClaim(DateTime today)
    {
        // 오늘 받을 칸이 없으면(오늘 이미 받았으면) 받지 않는다.
        int? claimableDay = GetClaimableDay(today);
        if (claimableDay == null)
        {
            return false;
        }

        // 오늘 받을 칸까지 받은 것으로 하고, 마지막 수령 날짜를 오늘(시각은 버린다)로 바꾼다.
        ClaimedCount = claimableDay.Value;
        LastClaimDate = today.Date;
        return true;
    }
}
