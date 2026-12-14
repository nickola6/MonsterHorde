using System.Collections;
using UnityEngine;

public class AttentionBadge : MonoBehaviour
{
    private const float FullCircle = 2f * Mathf.PI;
    private const float WaveOffset = 1f;
    private const float NormalizedWaveRange = 2f;
    private const float FlatScale = 1f;
    private const float PulseFrame = 0.02f;

    [SerializeField] private float _pulsePeriod = 0.8f;
    [SerializeField] private float _minScale = 0.85f;
    [SerializeField] private float _maxScale = 1.15f;

    private void OnEnable()
    {
        StartCoroutine(Pulse());
    }

    public void SetVisible(bool value)
    {
        gameObject.SetActive(value);
    }

    private IEnumerator Pulse()
    {
        WaitForSecondsRealtime wait = new WaitForSecondsRealtime(PulseFrame);

        while (enabled)
        {
            float wave = Mathf.Sin(Time.unscaledTime / _pulsePeriod * FullCircle);
            float waveFactor = (wave + WaveOffset) / NormalizedWaveRange;
            float scale = Mathf.Lerp(_minScale, _maxScale, waveFactor);

            transform.localScale = new Vector3(scale, scale, FlatScale);

            yield return wait;
        }
    }
}