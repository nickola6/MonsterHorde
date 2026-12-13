using UnityEngine;

public class ContactDamager : MonoBehaviour
{
    [SerializeField] private TargetDetectionArea _detectionArea;
    [SerializeField] private Damager _damager;

    private void OnEnable()
    {
        _detectionArea.TargetEntered += OnTargetEntered;
    }

    private void OnDisable()
    {
        _detectionArea.TargetEntered -= OnTargetEntered;
    }

    private void OnTargetEntered(Collider2D targetCollider)
    {
        if (targetCollider.TryGetComponent<IDamageable>(out IDamageable target) == false)
            return;

        _damager.ApplyDamage(target);
    }
}