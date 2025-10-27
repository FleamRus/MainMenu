using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;

public class ClickPunch : MonoBehaviour, IPointerClickHandler
{
    [Header("Параметры удара")]
    [SerializeField] private float _punchScale = 0.2f;
    [SerializeField] private float _duration = 0.25f;
    [SerializeField] private int _vibrato = 8;
    [SerializeField] private float _elasticity = 1f;

    private Tween _currentTween;

    public void OnPointerClick(PointerEventData eventData)
    {
        _currentTween?.Kill();

        _currentTween = transform.DOPunchScale(Vector3.one * _punchScale, _duration, _vibrato, _elasticity);
    }
}
