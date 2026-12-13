using UnityEngine;

public class TrapReloadView : MonoBehaviour
{
    [SerializeField] private SpriteRenderer _spriteRenderer;
    [SerializeField] private SpriteRenderer _reloadIndicator;

    private const float FilledAlpha = 1f;
    private const float ReloadAlpha = 0.2f;

    private Color _filledColor;

    private void Awake()
    {
        float red = _spriteRenderer.color.r;
        float green = _spriteRenderer.color.g;
        float blue = _spriteRenderer.color.b;

        _filledColor = new Color(red, green, blue, FilledAlpha);
        SetFilled();
    }

    public void SetProgress(float progress)
    {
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
        _spriteRenderer.color = _filledColor;
        _reloadIndicator.enabled = false;
    }

    private void SetReloading(float progress)
    {
        Color reloadColor = _filledColor;
        reloadColor.a = ReloadAlpha;

        _spriteRenderer.color = reloadColor;
        _reloadIndicator.enabled = true;
        _reloadIndicator.size = _spriteRenderer.size * progress;
    }
}
