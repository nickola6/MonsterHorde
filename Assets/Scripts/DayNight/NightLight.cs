using UnityEngine;

public class NightLight : MonoBehaviour
{
    [SerializeField] private CanvasGroup _canvasGroup;

    public void SetActive(bool isActive)
    {
        if (_canvasGroup == null)
            return;

        _canvasGroup.alpha = isActive ? 1f : 0f;
        _canvasGroup.blocksRaycasts = isActive;
    }
}
