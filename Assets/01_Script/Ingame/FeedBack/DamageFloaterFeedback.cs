using UnityEngine;

// 맞을 때마다 풀에서 DamageFloater를 꺼내 대미지 숫자를 띄우고, 끝나면 풀에 돌려주는 연출 컴포넌트.
public class DamageFloaterFeedback : MonoBehaviour, IFeedback
{
    [Header("대미지 숫자 프리팹")]
    [SerializeField] private DamageFloater _damageFloaterPrefab;

    [Header("랜덤 오프셋 (축마다 -값 ~ +값)")]
    [SerializeField] private Vector2 _randomOffsetRange = new Vector2(0.3f, 0.2f);

    private PrefabPool<DamageFloater> _pool;

    private void Awake()
    {
        // 프리팹 칸이 비어 있으면 오류로 알린다.
        if (_damageFloaterPrefab == null)
        {
            Debug.LogError("DamageFloaterFeedback: _damageFloaterPrefab 칸에 DamageFloater 프리팹을 연결하세요.", this);
            return;
        }

        // 숫자를 다시 쓸 풀을 만든다.
        _pool = new PrefabPool<DamageFloater>(_damageFloaterPrefab);
    }

    public void Play(ClickInfo clickInfo)
    {
        // 풀이 없으면 띄우지 않는다.
        if (_pool == null)
        {
            return;
        }

        // 맞은 자리에 랜덤 오프셋을 더해 숫자들이 겹치지 않게 한다.
        Vector2 offset = new Vector2(
            Random.Range(-_randomOffsetRange.x, _randomOffsetRange.x),
            Random.Range(-_randomOffsetRange.y, _randomOffsetRange.y));
        Vector2 spawnPosition = clickInfo.HitPosition + offset;

        // 풀에서 꺼내 옮긴 자리에 띄우고, 끝나면 풀에 돌려준다.
        DamageFloater damageFloater = _pool.Get();
        damageFloater.Show(new ClickInfo(clickInfo.Damage, spawnPosition, clickInfo.ClickType), _pool.Release);
    }
}
