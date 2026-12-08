using System;

// 기기 시계로 오늘 날짜를 내어 주는 클래스.
public class DeviceDateProvider : IDateProvider
{
    // 기기 시계의 오늘(시각 없음).
    public DateTime Today => DateTime.Today;
}
