// 업그레이드 레벨을 불러오고 저장하는 저장소의 약속.
public interface IUpgradeRepository
{
    // 해당 종류의 레벨을 불러온다. 저장된 값이 없으면 0을 돌려준다.
    int LoadLevel(UpgradeType type);

    // 해당 종류의 레벨을 그 종류의 자리에 저장한다.
    void SaveLevel(UpgradeType type, int level);
}