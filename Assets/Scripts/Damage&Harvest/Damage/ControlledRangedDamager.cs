public class ControlledRangedDamager : RangedDamager
{
    protected override void OnEnable() { }

    protected override void OnDisable()
    {
        StopAttack();
    }
}