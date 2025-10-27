using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;

public class HoverBounce : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [Header("Настройки анимации")]
    [SerializeField] private float _scaleUp = 1.2f;
    [SerializeField] private float _duration = 0.3f;
    [SerializeField] private Ease _easeIn = Ease.OutBack;
    [SerializeField] private Ease _easeOut = Ease.InBack;

    private Vector3 _defaultScale;
    private Tween _currentTween;

    private void Awake()
    {
        _defaultScale = transform.localScale;
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        _currentTween?.Kill();

        _currentTween = transform.DOScale(_defaultScale * _scaleUp, _duration).SetEase(_easeIn);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        _currentTween?.Kill();

        _currentTween = transform.DOScale(_defaultScale, _duration).SetEase(_easeOut);
    }
}
