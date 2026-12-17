using UnityEngine;

[RequireComponent(typeof(DelayedAreaDamager))]
[RequireComponent(typeof(Collider2D))]
public class Bomb : Trap
{
    private DelayedAreaDamager _damager;

    private void Awake()
    {
        _damager = GetComponent<DelayedAreaDamager>();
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