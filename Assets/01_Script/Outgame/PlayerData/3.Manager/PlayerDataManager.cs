using Cysharp.Threading.Tasks;
using UnityEngine;

// 서버에서 받은 진행 데이터 저장소를 씬이 바뀌어도 들고 있다가, 재화와 업그레이드 매니저에 같은 저장소를 넘겨주는 싱글톤 클래스.
public class PlayerDataManager : SingletonBehaviour<PlayerDataManager>
{
    private ServerPlayerDataRepository _repository;

    // 두 속성은 타입만 다르고 같은 저장소를 돌려준다.
    public ICurrencyRepository CurrencyRepository => _repository;
    public IUpgradeRepository UpgradeRepository => _repository;

    protected override void Awake()
    {
        // 싱글톤 등록을 먼저 마친다.
        base.Awake();

        // 진행 데이터는 LoginScene에서 받고 GameScene에서 쓰므로 씬이 바뀌어도 파괴되지 않게 한다.
        DontDestroyOnLoad(gameObject);
    }

    public async UniTask LoadAsync()
    {
        // 데이터를 모두 읽은 뒤에 저장소를 바꿔, 읽다 실패하면 반쯤 읽은 저장소가 매니저에 넘어가지 않게 한다.
        ServerPlayerDataRepository repository = new ServerPlayerDataRepository();
        await repository.LoadAsync();
        _repository = repository;
    }
}
