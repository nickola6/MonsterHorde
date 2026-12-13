using System;
using System.Collections;
using UnityEngine;

public class DelayedAreaDamager : Damager
{
    [SerializeField] private TargetDetectionArea _detectionArea;
    [SerializeField] private float _delay = 1f;

    private Coroutine _attackCoroutine;
    private WaitForSeconds _delayWait;

    public event Action AttackCompleted;

    private void Awake()
    {
        _delayWait = new WaitForSeconds(_delay);
    }

    private void OnDisable()
    {
        StopAttack();
    }

    public void StartAttack()
    {
        if (_attackCoroutine != null)
        {
            return;
        }

        _attackCoroutine = StartCoroutine(AttackRoutine(_delayWait));
    }

    public void StopAttack()
    {
        if (_attackCoroutine == null)
        {
            return;
        }

        StopCoroutine(_attackCoroutine);
        _attackCoroutine = null;
    }

    private IEnumerator AttackRoutine(WaitForSeconds delayWait)
    {
        yield return delayWait;

        foreach (Collider2D targetCollider in _detectionArea.Targets)
        {
            if (targetCollider == null)
            {
                continue;
            }

            if (targetCollider.TryGetComponent<IDamageable>(out IDamageable target) == false)
            {
                continue;
            }

            ApplyDamage(target);
        }

        _attackCoroutine = null;
        AttackCompleted?.Invoke();
    }
}
