using System;
using UnityEngine;
using UnityEngine.EventSystems;

public class JoystickView : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IDragHandler
{
    private const float DirectionChangeThreshold = 0.01f;
    private const float MaxDirectionMagnitude = 1f;

    [SerializeField] private RectTransform _area;
    [SerializeField] private RectTransform _handle;
    [SerializeField] private float _radius = 120f;
    [SerializeField] private GameSettings _settings;

    private Vector2 _currentDirection;

    public event Action<Vector2> DirectionChanged;

    public void SetVisible(bool value)
    {
        gameObject.SetActive(value);
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        UpdateDirection(eventData.position);
    }

    public void OnDrag(PointerEventData eventData)
    {
        UpdateDirection(eventData.position);
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        ResetDirection();
    }

    private void UpdateDirection(Vector2 pointerPosition)
    {
        if (_settings.FloatingJoystick)
            _area.position = pointerPosition;

        Vector2 offset = (pointerPosition - (Vector2)_area.position) / _radius;
        offset = Vector2.ClampMagnitude(offset, MaxDirectionMagnitude);

        _handle.localPosition = offset * _radius;

        if ((offset - _currentDirection).sqrMagnitude < DirectionChangeThreshold * DirectionChangeThreshold)
            return;

        _currentDirection = offset;

        DirectionChanged?.Invoke(_currentDirection);
    }

    private void ResetDirection()
    {
        _handle.localPosition = Vector2.zero;

        if (_currentDirection == Vector2.zero)
            return;

        _currentDirection = Vector2.zero;

        DirectionChanged?.Invoke(_currentDirection);
    }
}
