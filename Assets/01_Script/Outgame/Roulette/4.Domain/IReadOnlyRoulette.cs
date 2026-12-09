using System;

// 룰렛을 읽기만 하는 약속. 상태를 바꾸는 메서드는 넣지 않는다.
public interface IReadOnlyRoulette
{
    // 하루에 돌릴 수 있는 횟수(1 이상).
    int DailySpinCount { get; }

    // 저장된 횟수(0~DailySpinCount). 어제 값일 수 있다.
    int SpinCount { get; }

    // 마지막으로 돌린 날짜(시각 없음). 돌린 적이 없으면 null이다.
    DateTime? LastSpinDate { get; }

    // 오늘 돌린 횟수.
    int GetTodaySpinCount(DateTime today);

    // 오늘 남은 횟수.
    int GetRemainingCount(DateTime today);

    // 오늘 돌릴 수 있는가.
    bool CanSpin(DateTime today);
}
