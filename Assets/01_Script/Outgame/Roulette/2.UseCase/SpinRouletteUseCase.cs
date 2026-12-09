// 룰렛을 돌리는 일을 맡는 유스케이스 클래스.
public class SpinRouletteUseCase
{
    public bool CanExecute()
    {
        // 오늘 돌릴 수 있는지는 매니저가 오늘 날짜로 판단한 값을 그대로 쓴다.
        return RouletteManager.Instance.CanSpin;
    }

    public bool Execute()
    {
        // 오늘 돌릴 수 없으면 아무것도 바꾸지 않고 끝낸다.
        if (!CanExecute())
        {
            return false;
        }

        // 칸을 고르고 횟수를 기록해 저장한다. 돌리지 못했으면 보상을 주지 않는다.
        RouletteManager manager = RouletteManager.Instance;
        if (!manager.TrySpin(out int slice))
        {
            return false;
        }

        // 돌린 칸의 보상을 준다.
        CurrencyManager.Instance.Add(manager.GetReward(slice));
        return true;
    }
}
