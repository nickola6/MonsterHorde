using System;
using System.Collections;
using UnityEngine;

public abstract class RangedDamager : Attacker
{
    [SerializeField] private TargetDetectionArea _detectionArea;
    [SerializeField] private LineOfSight _lineOfSight;
    [SerializeField] private DamageWeapon _weapon;
    [SerializeField] private float _attackInterval = 0.5f;
    [SerializeField] private LayerMask _attackLayers;

    private Coroutine _attackCoroutine;
    private bool _isShoot;

    public event Action ShotFired;
    public event Action Stopped;

    public bool IsShoot => _isShoot;

    protected TargetDetectionArea DetectionArea => _detectionArea;

    protected virtual void OnEnable()
    {
        _detectionArea.TargetEntered += OnTargetEntered;
        _detectionArea.TargetExited += OnTargetExited;
    }

    protected virtual void OnDisable()
    {
        _detectionArea.TargetEntered -= OnTargetEntered;
        _detectionArea.TargetExited -= OnTargetExited;
        StopAttack();
    }

    public override void StartAttack()
    {
        if (_isShoot)
            return;

        _isShoot = true;
        _attackCoroutine = StartCoroutine(AttackRoutine());
    }

    public override void StopAttack()
    {
        if (_isShoot == false)
            return;

        _isShoot = false;

        if (_attackCoroutine != null)
            StopCoroutine(_attackCoroutine);

        _attackCoroutine = null;
        _weapon.ResetAim();
        Stopped?.Invoke();
    }

    protected virtual void OnTargetEntered(Collider2D target)
    {
        StartAttack();
    }

    protected virtual void OnTargetExited(Collider2D target)
    {
        if (_detectionArea.HasTargets)
            return;

        StopAttack();
    }

    private IEnumerator AttackRoutine()
    {
        WaitForSeconds wait = new WaitForSeconds(_attackInterval);

        while (_isShoot)
        {
            TryAttack();
            yield return wait;
        }

        _attackCoroutine = null;
    }

    private void TryAttack()
    {
        if (TryGetClosestTarget(out Collider2D target) == false)
        {
            _weapon.ResetAim();
            return;
        }

        Vector2 direction = (Vector2)target.bounds.center - (Vector2)_weapon.transform.position;

        if (direction.sqrMagnitude <= Mathf.Epsilon)
        {
            _weapon.ResetAim();
            return;
        }

        _weapon.Aim(direction);
        _weapon.Attack(direction);
        ShotFired?.Invoke();
    }

    private bool TryGetClosestTarget(out Collider2D closestTarget)
    {
        closestTarget = null;
        float closestDistance = float.MaxValue;

        foreach (Collider2D target in _detectionArea.Targets)
        {
            if (target == null)
                continue;

            if ((_attackLayers.value & (1 << target.gameObject.layer)) == 0)
                continue;

            if (_lineOfSight.CanSee(target) == false)
                continue;

            float distance = ((Vector2)target.bounds.center - (Vector2)_weapon.transform.position).sqrMagnitude;

            if (distance >= closestDistance)
                continue;

            closestDistance = distance;
            closestTarget = target;
        }

        return closestTarget != null;
    }
}