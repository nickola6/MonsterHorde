using UnityEngine;

public class AutoRangedDamager : RangedDamager
{
    protected override void OnEnable()
    {
        base.OnEnable();

        if (DetectionArea.HasTargets)
            StartAttack();
    }
}