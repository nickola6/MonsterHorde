using UnityEngine;

[RequireComponent(typeof(ControlledRangedDamager))]
public class Crossbow : Trap
{
    private const int ShotsPerBurst = 20;

    private RangedDamager _rangedDamager;
    private int _shotsFired;

    private void Awake()
    {
        _rangedDamager = GetComponent<RangedDamager>();
        _rangedDamager.ShotFired += OnShotFired;
    }

    protected override void OnActivate()
    {
        _shotsFired = 0;
        _rangedDamager.StartAttack();
    }

    protected override void OnTargetsEmpty()
    {
        _rangedDamager.StopAttack();
        CompleteActivation();
    }

    protected override void OnTrapDisabled()
    {
        _rangedDamager.StopAttack();
    }

    private void OnDestroy()
    {
        _rangedDamager.ShotFired -= OnShotFired;
    }

    private void OnShotFired()
    {
        _shotsFired++;

        if (_shotsFired < ShotsPerBurst)
        {
            return;
        }

        _rangedDamager.StopAttack();
        CompleteActivation();
    }
}
