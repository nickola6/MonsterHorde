using UnityEngine;

[RequireComponent(typeof(Health))]
[RequireComponent(typeof(Collider2D))]
public class Barricade : Trap
{
    private Health _health;

    private void Awake()
    {
        _health = GetComponent<Health>();
    }

    private void OnEnable()
    {
        _health.Died += OnDied;
    }

    private void OnDisable()
    {
        _health.Died -= OnDied;
    }

    protected override void OnActivate()
    {
    }

    private void OnDied()
    {
        Destroy(gameObject);
        NotifyDied();
    }
}
