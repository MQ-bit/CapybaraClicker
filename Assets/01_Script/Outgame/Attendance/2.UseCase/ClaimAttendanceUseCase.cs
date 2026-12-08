// 오늘 출석 보상을 받는 일을 맡는 유스케이스 클래스. Execute는 이슈 2에서 더한다.
public class ClaimAttendanceUseCase
{
    public bool CanExecute()
    {
        // 오늘 받을 수 있는지는 매니저가 오늘 날짜로 판단한 값을 그대로 쓴다.
        return AttendanceManager.Instance.CanClaim;
    }
}
