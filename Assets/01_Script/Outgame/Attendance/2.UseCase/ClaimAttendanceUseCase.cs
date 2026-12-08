// 오늘 출석 보상을 받는 일(출석 기록 + 보상 지급)을 맡는 유스케이스 클래스.
public class ClaimAttendanceUseCase
{
    public bool CanExecute()
    {
        // 오늘 받을 수 있는지는 매니저가 오늘 날짜로 판단한 값을 그대로 쓴다.
        return AttendanceManager.Instance.CanClaim;
    }

    public bool Execute()
    {
        // 오늘 받을 수 없으면 아무것도 바꾸지 않고 끝낸다.
        if (!CanExecute())
        {
            return false;
        }

        // 기록하면 오늘 받을 칸이 바뀌므로 오늘 칸의 보상을 먼저 읽어 둔다.
        AttendanceManager manager = AttendanceManager.Instance;
        Currency reward = manager.GetReward(manager.ClaimableDay.Value);

        // 출석을 기록한다. 기록하지 못했으면 보상을 주지 않는다.
        if (!manager.TryClaim())
        {
            return false;
        }

        // 읽어 둔 보상을 준다.
        CurrencyManager.Instance.Add(reward);
        return true;
    }
}
