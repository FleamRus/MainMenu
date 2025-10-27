using DG.Tweening;
using UnityEngine;

public class ButtonPulce : MonoBehaviour
{
    [Header("Параметры пульсации")]
    [SerializeField] private float _pulseScale = 0.5f;
    [SerializeField] private float _duration = 1f;
    [SerializeField] private Ease _ease = Ease.InOutSine;

    private Tween _pulceTween;
    private Vector3 _defaultScale;

    private void OnEnable()
    {
        _defaultScale = transform.localScale;

        _pulceTween = transform.DOScale(_defaultScale * _pulseScale, _duration).SetEase(_ease).SetLoops(-1, LoopType.Yoyo);
    }

    private void OnDisable()
    {
        _pulceTween?.Kill();

        transform.localScale = _defaultScale;
    }
}
