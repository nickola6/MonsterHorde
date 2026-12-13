using UnityEngine;

[RequireComponent(typeof(DelayedAreaDamager))]
public class Bomb : Trap
{
    private const float BaseDamageMultiplier = 3f;

    private DelayedAreaDamager _delayedAreaDamager;

    private void Awake()
    {
        _delayedAreaDamager = GetComponent<DelayedAreaDamager>();
        _delayedAreaDamager.AttackCompleted += OnAttackCompleted;
        _delayedAreaDamager.SetDamage(_delayedAreaDamager.Damage * BaseDamageMultiplier);
    }

    private void OnDestroy()
    {
        _delayedAreaDamager.AttackCompleted -= OnAttackCompleted;
    }

    protected override void OnActivate()
    {
        _delayedAreaDamager.StartAttack();
    }

    protected override void OnTrapDisabled()
    {
        _delayedAreaDamager.StopAttack();
    }

    private void OnAttackCompleted()
    {
        CompleteActivation();
    }
}
