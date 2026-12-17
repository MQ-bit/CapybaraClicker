using Cysharp.Threading.Tasks;
using UnityEngine;

// 서버에서 받은 진행 데이터 저장소를 씬이 바뀌어도 들고 있다가, 재화와 업그레이드 매니저에 같은 저장소를 넘겨주는 싱글톤 클래스.
public class PlayerDataManager : SingletonBehaviour<PlayerDataManager>
{
    // 골드처럼 모아서 보내는 변경을 서버에 보내는 간격(초).
    [SerializeField] private float _saveInterval = 3f;

    private ServerPlayerDataRepository _repository;
    private float _elapsed;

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

    private void Update()
    {
        // 진행 데이터를 받기 전에는 보낼 것이 없다.
        if (_repository == null)
        {
            return;
        }

        // 일시 정지로 timeScale이 0이어도 저장은 멈추지 않게 실제 흐른 시간을 쌓는다.
        _elapsed += Time.unscaledDeltaTime;
        if (_elapsed < _saveInterval)
        {
            return;
        }

        // 시간을 초기화하고, 바뀐 값이 있을 때만 서버에 보낸다.
        _elapsed = 0f;
        _repository.SendIfDirty();
    }

    public async UniTask LoadAsync()
    {
        // 데이터를 모두 읽은 뒤에 저장소를 바꿔, 읽다 실패하면 반쯤 읽은 저장소가 매니저에 넘어가지 않게 한다.
        string token = AccountManager.Instance.AccessToken;
        ServerPlayerDataRepository repository = new ServerPlayerDataRepository(token);
        await repository.LoadAsync();
        _repository = repository;
    }
}
