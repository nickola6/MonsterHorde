using UnityEngine;

public class TrapVisuals : MonoBehaviour
{
    private const float FilledAlpha = 1f;
    private const float ReloadAlpha = 0.2f;

    [SerializeField] private SpriteRenderer _spriteRenderer;
    [SerializeField] private MonoBehaviour _reloadIndicator;

    private SpriteRenderer _sprite;
    private SpriteRenderer _indicator;
    private Color _filledColor;

    private void Awake()
    {
        _filledColor = new Color(_sprite.color.r, _sprite.color.g, _sprite.color.b, FilledAlpha);
        SetFilled();
    }

    public void SetReloadProgress(float progress)
    {
        if (_sprite == null || _indicator == null)
        {
            return;
        }

        float clampedProgress = Mathf.Clamp01(progress);

        if (clampedProgress <= 0f)
        {
            SetFilled();
            return;
        }

        SetReloading(clampedProgress);
    }

    private void SetFilled()
    {
        _sprite.color = _filledColor;
        _indicator.enabled = false;
    }

    private void SetReloading(float progress)
    {
        Color reloadColor = _filledColor;
        reloadColor.a = ReloadAlpha;

        _sprite.color = reloadColor;
        _indicator.enabled = true;
        _indicator.size = _sprite.size * progress;
    }
}
