// 룰렛을 돌리는 일을 맡는 유스케이스 클래스.
public class SpinRouletteUseCase
{
    public bool CanExecute()
    {
        // 오늘 돌릴 수 있는지는 매니저가 오늘 날짜로 판단한 값을 그대로 쓴다.
        return RouletteManager.Instance.CanSpin;
    }
}
