using System;

// 오늘 날짜를 내어 주는 약속. 테스트와 기기 시계를 바꿔 끼우는 자리다.
public interface IDateProvider
{
    // 시각 없는 오늘 날짜.
    DateTime Today { get; }
}
