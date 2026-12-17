using UnityEngine;

[RequireComponent(typeof(IntervalDamager))]
[RequireComponent(typeof(Collider2D))]
public class Spikes : Trap
{
    private IntervalDamager _damager;

    private void Awake()
    {
        _damager = GetComponent<IntervalDamager>();
        _damager.AttackCompleted += OnAttackCompleted;
    }

    private void OnDestroy()
    {
        _damager.AttackCompleted -= OnAttackCompleted;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (AttackArea != null)
        {
            return;
        }

        if (other.TryGetComponent<IDamageable>(out _) == false)
        {
            return;
        }

        BeginActivation();
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        if (AttackArea != null)
        {
            return;
        }

        if (IsBusy)
        {
            return;
        }

        if (other.TryGetComponent<IDamageable>(out _) == false)
        {
            return;
        }

        BeginActivation();
    }

    protected override void OnActivate()
    {
        _damager.StartAttack();
    }

    protected override void OnTrapDisabled()
    {
        _damager.StopAttack();
    }

    private void OnAttackCompleted()
    {
        CompleteActivation();
    }
}