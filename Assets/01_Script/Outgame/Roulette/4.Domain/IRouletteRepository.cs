// 룰렛 상태를 불러오는 저장소의 약속.
public interface IRouletteRepository
{
    // 저장된 룰렛 상태를 돌려준다. 값이 없으면 0회, 날짜 없음이다.
    Roulette Load();

    // 오늘 돌린 횟수와 마지막으로 돌린 날짜를 함께 저장한다.
    void Save(IReadOnlyRoulette roulette);
}
