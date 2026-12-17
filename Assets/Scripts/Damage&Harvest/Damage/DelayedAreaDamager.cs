using UnityEngine;

public class DelayedAreaDamager : PeriodicDamager
{
    [SerializeField] private TargetDetectionArea _detectionArea;

    protected override void ApplyHit()
    {
        foreach (Collider2D targetCollider in _detectionArea.Targets)
        {
            if (targetCollider == null)
                continue;

            if (targetCollider.TryGetComponent<IDamageable>(out IDamageable target) == false)
                continue;

            ApplyDamage(target);
        }
    }
}