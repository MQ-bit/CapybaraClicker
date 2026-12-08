using System;

// 출석을 읽기만 하는 약속. 상태를 바꾸는 메서드는 넣지 않는다.
public interface IReadOnlyAttendance
{
    // 지금까지 받은 칸 수(0~7).
    int ClaimedCount { get; }

    // 마지막으로 받은 날짜(시각 없음). 받은 적이 없으면 null이다.
    DateTime? LastClaimDate { get; }

    // 오늘 받을 수 있는가.
    bool CanClaim(DateTime today);

    // 오늘 받을 칸(1~7). 오늘 이미 받았으면 null이다.
    int? GetClaimableDay(DateTime today);

    // 체크로 보일 칸 수.
    int GetCheckedCount(DateTime today);
}
