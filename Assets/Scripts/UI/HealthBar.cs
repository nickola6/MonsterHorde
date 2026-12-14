using System;
using UnityEngine;

public class HealthBar : MonoBehaviour
{
    [SerializeField] private Health _health;

    public event Action<float> HealthChanged;

    private void OnEnable()
    {
        _health.DamageTaken += OnDamageTaken;
    }

    private void OnDisable()
    {
        _health.DamageTaken -= OnDamageTaken;
    }

    private void OnDamageTaken(float currentHealth, float maxHealth)
    {
        float value = maxHealth > 0f ? Mathf.Clamp01(currentHealth / maxHealth) : 0f;

        HealthChanged?.Invoke(value);
    }
}
