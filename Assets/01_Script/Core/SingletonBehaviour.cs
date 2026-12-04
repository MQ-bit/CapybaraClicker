using UnityEngine;

// 상속한 클래스를 씬에 하나만 남기는 싱글톤 베이스 클래스
public abstract class SingletonBehaviour<T> : MonoBehaviour where T : SingletonBehaviour<T>
{
    private static T _instance;

    public static T Instance => _instance;

    protected virtual void Awake()
    {
        // 이미 다른 인스턴스가 있으면 자기 오브젝트를 파괴하고 끝낸다.
        if (_instance != null && _instance != this)
        {
            Destroy(gameObject);
            return;
        }

        // 비어 있으면 자신을 넣고, 자식의 초기화를 부른다.
        _instance = (T)this;
        OnAwake();
    }

    // 살아남은 인스턴스일 때만 Awake에서 한 번 불린다. 자식은 여기서 자기 초기화를 한다.
    protected virtual void OnAwake()
    {
    }

    protected virtual void OnDestroy()
    {
        // 등록된 인스턴스가 자신이면 비운다.
        if (_instance == this)
        {
            _instance = null;
        }
    }
}
