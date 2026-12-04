using UnityEngine;
using UnityEngine.Pool;

// 프리팹 하나의 복제본을 꺼냈다 돌려받으며 다시 쓰는 풀. 꺼낼 때 켜고 돌려받을 때 끈다.
public class PrefabPool<T> where T : Component
{
    private readonly T _prefab;
    private readonly ObjectPool<T> _pool;

    public PrefabPool(T prefab, int defaultCapacity = 10, int maxSize = 50)
    {
        // 프리팹을 기억하고, 만들기·꺼내기·돌려받기·버리기 규칙으로 풀을 만든다.
        _prefab = prefab;
        _pool = new ObjectPool<T>(
            Create,
            item => item.gameObject.SetActive(true),
            item => item.gameObject.SetActive(false),
            item => Object.Destroy(item.gameObject),
            true,
            defaultCapacity,
            maxSize);
    }

    public T Get()
    {
        // 쉬고 있는 복제본을 꺼내고, 없으면 새로 만든다.
        return _pool.Get();
    }

    public void Release(T item)
    {
        // 다 쓴 복제본을 끄고 풀에 돌려준다. 풀이 가득 차면 버린다.
        _pool.Release(item);
    }

    private T Create()
    {
        // 씬 맨 위에 만들어 카피바라의 움직임을 따라가지 않게 한다.
        return Object.Instantiate(_prefab);
    }
}
