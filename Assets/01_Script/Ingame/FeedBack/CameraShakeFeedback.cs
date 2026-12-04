using DG.Tweening;
using UnityEngine;

// 손으로 누를 때 메인 카메라를 잠깐 흔드는 연출 컴포넌트.
public class CameraShakeFeedback : MonoBehaviour, IFeedback
{
    [Header("화면 흔들기 (DOShakePosition)")]
    [SerializeField] private float _shakeDuration = 0.15f;
    [SerializeField] private float _shakeStrength = 0.12f;
    [SerializeField] private int _shakeVibrato = 10;

    private Transform _cameraTransform;
    private Vector3 _originalPosition;

    private void Awake()
    {
        // 메인 카메라를 찾고, 없으면 오류로 알린다.
        Camera mainCamera = Camera.main;
        if (mainCamera == null)
        {
            Debug.LogError("CameraShakeFeedback: MainCamera 태그가 붙은 카메라를 찾지 못했습니다.", this);
            return;
        }

        // 카메라 Transform과 원래 위치를 기억해 둔다.
        _cameraTransform = mainCamera.transform;
        _originalPosition = _cameraTransform.localPosition;
    }

    public void Play(ClickInfo clickInfo)
    {
        // 카메라가 없거나 오리의 자동 공격이면 흔들지 않는다.
        if (_cameraTransform == null || clickInfo.ClickType != ClickType.Manual)
        {
            return;
        }

        // 이전 흔들기 Tween을 끊고 원래 위치로 되돌린다.
        _cameraTransform.DOKill();
        _cameraTransform.localPosition = _originalPosition;

        // 원래 위치를 기준으로 흔든다.
        _cameraTransform.DOShakePosition(_shakeDuration, _shakeStrength, _shakeVibrato);
    }
}
