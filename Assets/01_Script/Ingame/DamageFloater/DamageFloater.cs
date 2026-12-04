using System;
using DG.Tweening;
using TMPro;
using UnityEngine;

// 맞은 자리에 대미지 숫자를 튀어나오게 띄웠다가 위로 올리며 흐리게 하는 컴포넌트. 풀은 모르고, 끝나면 받은 콜백으로 알린다.
public class DamageFloater : MonoBehaviour
{
    [Header("글자")]
    [SerializeField] private TextMeshPro _damageText;

    [Header("클릭 종류별 모양")]
    [SerializeField] private Color _manualColor = Color.white;
    [SerializeField] private float _manualScale = 1f;
    [SerializeField] private Color _autoColor = new Color(0.53f, 0.81f, 0.98f);
    [SerializeField] private float _autoScale = 0.85f;

    [Header("튀어나오기 (OutBack)")]
    [SerializeField] private float _popStartScale = 0.3f;
    [SerializeField] private float _popDuration = 0.2f;

    [Header("떠오르기와 흐려지기")]
    [SerializeField] private float _riseHeight = 1f;
    [SerializeField] private float _riseDuration = 0.8f;
    [SerializeField] private float _fadeStartTime = 0.4f;

    private Sequence _sequence;

    private void Awake()
    {
        // 글자 칸이 비어 있으면 오류로 알린다.
        if (_damageText == null)
        {
            Debug.LogError("DamageFloater: _damageText 칸에 자식 DamageText의 TextMeshPro를 연결하세요.", this);
        }
    }

    // onFinished: 연출이 끝났을 때 부를 일(풀에 돌려주기 등). 없으면 스스로 지운다.
    public void Show(ClickInfo clickInfo, Action<DamageFloater> onFinished = null)
    {
        // 글자가 없으면 띄울 수 없으므로 바로 끝낸다.
        if (_damageText == null)
        {
            Finish(onFinished);
            return;
        }

        // 다시 쓰는 경우를 위해 이전 Tween을 끊는다.
        _sequence?.Kill();

        // 클릭 종류에 따라 색과 크기를 고른다.
        bool isManual = clickInfo.ClickType == ClickType.Manual;
        float targetScale = isManual ? _manualScale : _autoScale;
        _damageText.color = isManual ? _manualColor : _autoColor;

        // 맞은 자리에 대미지 글자를 놓는다.
        _damageText.text = "+" + clickInfo.Damage.ToFormattedString();
        transform.position = clickInfo.HitPosition;
        transform.localScale = Vector3.one * (targetScale * _popStartScale);

        // 튀어나오기, 떠오르기, 흐려지기를 한 Sequence로 묶고 끝나면 알린다.
        float fadeDuration = Mathf.Max(0f, _riseDuration - _fadeStartTime);
        _sequence = DOTween.Sequence();
        _sequence.Join(transform.DOScale(targetScale, _popDuration).SetEase(Ease.OutBack));
        _sequence.Join(transform.DOMoveY(transform.position.y + _riseHeight, _riseDuration));
        _sequence.Insert(_fadeStartTime, DOTween.To(() => _damageText.alpha, alpha => _damageText.alpha = alpha, 0f, fadeDuration));
        _sequence.OnComplete(() => Finish(onFinished));
    }

    private void Finish(Action<DamageFloater> onFinished)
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
