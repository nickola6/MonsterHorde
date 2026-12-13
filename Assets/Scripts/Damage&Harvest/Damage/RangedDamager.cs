using System;
using System.Collections;
using UnityEngine;

public class RangedDamager : MonoBehaviour, IAttacker
{
    private enum ShootingMode
    {
        Automatic,
        Controlled
    }

    [SerializeField] private ShootingMode _shootingMode;
    [SerializeField] private TargetDetectionArea _detectionArea;
    [SerializeField] private LineOfSight _lineOfSight;
    [SerializeField] private DamageWeapon _weapon;
    [SerializeField] private float _attackInterval = 0.5f;

    private Coroutine _attackCoroutine;
    private bool _isShooting;

    public event Action ShotFired;
    public event Action Stopped;

    private void OnEnable()
    {
        if (_shootingMode == ShootingMode.Controlled)
        {
            return;
        }

        _detectionArea.TargetEntered += OnTargetEntered;
        _detectionArea.TargetExited += OnTargetExited;

        if (_detectionArea.HasTargets)
        {
            StartAttack();
        }
    }

    private void OnDisable()
    {
        _detectionArea.TargetEntered -= OnTargetEntered;
        _detectionArea.TargetExited -= OnTargetExited;
        StopAttack();
    }

    public void StartAttack()
    {
        if (_isShooting)
        {
            return;
        }

        _isShooting = true;
        _attackCoroutine = StartCoroutine(AttackRoutine());
    }

    public void StopAttack()
    {
        _isShooting = false;

        if (_attackCoroutine != null)
        {
            StopCoroutine(_attackCoroutine);
        }

        _attackCoroutine = null;
        _weapon.ResetAim();
        Stopped?.Invoke();
    }

    private void OnTargetEntered(Collider2D target)
    {
        StartAttack();
    }

    private void OnTargetExited(Collider2D target)
    {
        if (_detectionArea.HasTargets)
        {
            return;
        }

        StopAttack();
    }

    private IEnumerator AttackRoutine()
    {
        WaitForSeconds wait = new WaitForSeconds(_attackInterval);

        while (_isShooting)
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

        Vector2 direction = (Vector2)target.bounds.center
            - (Vector2)_weapon.transform.position;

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
            if (target == null || target.isTrigger)
            {
                continue;
            }

            if (_lineOfSight.CanSee(target) == false)
            {
                continue;
            }

            float distance = (
                (Vector2)target.bounds.center - (Vector2)_weapon.transform.position
            ).sqrMagnitude;

            if (distance >= closestDistance)
            {
                continue;
            }

            closestDistance = distance;
            closestTarget = target;
        }

        return closestTarget != null;
    }
}
