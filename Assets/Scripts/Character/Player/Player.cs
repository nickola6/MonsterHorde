using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Health))]
[RequireComponent(typeof(RangedDamager))]
public class Player : MonoBehaviour
{
    [SerializeField] private HarvestArea _harvestableArea;
    [SerializeField] private TargetDetectionArea _targetDetectionArea;

    private Health _health;
    private RangedDamager _rangedDamager;

    public IDamageable Health => _health;
    public TargetDetectionArea TargetDetectionArea => _targetDetectionArea;
    public IReadOnlyCollection<Resource> Resources => _harvestableArea.Targets;

    private void Awake()
    {
        _health = GetComponent<Health>();
        _rangedDamager = GetComponent<RangedDamager>();
    }

    private void OnEnable()
    {
        _targetDetectionArea.TargetEntered += OnTargetEntered;
        _targetDetectionArea.TargetExited += OnTargetExited;

        if (_targetDetectionArea.HasTargets)
            _rangedDamager.StartAttack();
    }

    private void OnDisable()
    {
        _targetDetectionArea.TargetEntered -= OnTargetEntered;
        _targetDetectionArea.TargetExited -= OnTargetExited;
        _rangedDamager.StopAttack();
    }

    private void OnTargetEntered(Collider2D target)
    {
        _rangedDamager.StartAttack();
    }

    private void OnTargetExited(Collider2D target)
    {
        if (_targetDetectionArea.HasTargets)
            return;

        _rangedDamager.StopAttack();
    }
}