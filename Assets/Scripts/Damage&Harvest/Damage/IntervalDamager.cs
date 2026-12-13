using System.Collections;
using UnityEngine;

public class IntervalDamager : Damager, IAttacker
{
    [SerializeField] private TargetDetectionArea _detectionArea;
    [SerializeField] private float _hitInterval = 1f;

    private Coroutine _attackCoroutine;
    private WaitForSeconds _hitWait;

    private void Awake()
    {
        _hitWait = new WaitForSeconds(_hitInterval);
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

        _attackCoroutine = StartCoroutine(AttackRoutine(_hitWait));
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

    private IEnumerator AttackRoutine(WaitForSeconds hitWait)
    {
        while (HasAttackRequest())
        {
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

            yield return hitWait;
        }
    }

    private bool HasAttackRequest()
    {
        return _attackCoroutine != null;
    }
}
