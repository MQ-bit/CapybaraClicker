using System;
using DG.Tweening;
using UnityEngine;

// 맞은 자리에 이펙트를 랜덤하게 돌려 놓고, 커지며 흐려지게 하는 컴포넌트. 풀은 모르고, 끝나면 받은 콜백으로 알린다.
[RequireComponent(typeof(SpriteRenderer))]
public class HitEffect : MonoBehaviour
{
    [Header("커지며 흐려지기")]
    [SerializeField] private float _startScale = 0.2f;
    [SerializeField] private float _endScale = 0.5f;
    [SerializeField] private float _duration = 0.3f;
    [SerializeField] private float _maxRandomRotation = 180f;

    private SpriteRenderer _spriteRenderer;
    private Color _originalColor;
    private Sequence _sequence;

    private void Awake()
    {
        // SpriteRenderer를 찾고 원래 색을 기억해 둔다.
        _spriteRenderer = GetComponent<SpriteRenderer>();
        _originalColor = _spriteRenderer.color;
    }

    // onFinished: 연출이 끝났을 때 부를 일(풀에 돌려주기 등). 없으면 스스로 지운다.
    public void Play(Vector2 position, Action<HitEffect> onFinished = null)
    {
        // 다시 쓰는 경우를 위해 이전 Tween을 끊는다.
        _sequence?.Kill();

        // 맞은 자리에 랜덤하게 돌려 놓고, 작은 크기와 원래 색으로 되돌린다.
        transform.SetPositionAndRotation(position, Quaternion.Euler(0f, 0f, UnityEngine.Random.Range(-_maxRandomRotation, _maxRandomRotation)));
        transform.localScale = Vector3.one * _startScale;
        _spriteRenderer.color = _originalColor;

        // 커지기와 흐려지기를 함께 돌리고, 끝나면 알린다.
        _sequence = DOTween.Sequence();
        _sequence.Join(transform.DOScale(_endScale, _duration).SetEase(Ease.OutQuad));
        _sequence.Join(_spriteRenderer.DOFade(0f, _duration).SetEase(Ease.InQuad));
        _sequence.OnComplete(() => Finish(onFinished));
    }

    private void Finish(Action<HitEffect> onFinished)
    {
        // 받은 일이 있으면 맡기고, 없으면 스스로 지운다.
        if (onFinished != null)
        {
            onFinished(this);
            return;
        }

        Destroy(gameObject);
    }

    private void OnDestroy()
    {
        // 먼저 사라졌으면 남은 Tween을 끊는다.
        _sequence?.Kill();
    }
}
