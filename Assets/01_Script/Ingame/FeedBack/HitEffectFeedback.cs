using UnityEngine;

// 맞을 때마다 풀에서 HitEffect를 꺼내 맞은 자리에 재생하고, 끝나면 풀에 돌려주는 연출 컴포넌트.
public class HitEffectFeedback : MonoBehaviour, IFeedback
{
    [Header("이펙트 프리팹 (HitEffect 필요)")]
    [SerializeField] private HitEffect _hitEffectPrefab;

    private PrefabPool<HitEffect> _pool;

    private void Awake()
    {
        // 프리팹 칸이 비어 있으면 오류로 알린다.
        if (_hitEffectPrefab == null)
        {
            Debug.LogError("HitEffectFeedback: _hitEffectPrefab 칸에 HitEffect 프리팹을 연결하세요.", this);
            return;
        }

        // 이펙트를 다시 쓸 풀을 만든다.
        _pool = new PrefabPool<HitEffect>(_hitEffectPrefab);
    }

    public void Play(ClickInfo clickInfo)
    {
        // 풀이 없으면 띄우지 않는다.
        if (_pool == null)
        {
            return;
        }

        // 풀에서 꺼내 재생하고, 끝나면 풀에 돌려준다.
        HitEffect hitEffect = _pool.Get();
        hitEffect.Play(clickInfo.HitPosition, _pool.Release);
    }
}
