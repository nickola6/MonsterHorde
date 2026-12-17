using System;
using System.Collections;
using UnityEngine;

public abstract class PeriodicDamager : Attacker
{
    [SerializeField] private float _damage = 5f;
    [SerializeField] private int _hitsCount = 1;
    [SerializeField] private float _hitInterval = 1f;

    private Coroutine _attackCoroutine;

    public float Damage => _damage;

    public event Action AttackCompleted;

    private void OnDisable()
    {
        StopAttack();
    }

    public override void StartAttack()
    {
        if (_attackCoroutine != null)
            return;

        _attackCoroutine = StartCoroutine(AttackRoutine());
    }

    public override void StopAttack()
    {
        if (_attackCoroutine == null)
            return;

        StopCoroutine(_attackCoroutine);
        _attackCoroutine = null;
    }

    public void SetDamage(float damage)
    {
        _damage = Mathf.Max(0f, damage);
    }

    protected void ApplyDamage(IDamageable target)
    {
        if (target == null || _damage <= 0f)
            return;

        target.TakeDamage(_damage);
    }

    protected abstract void ApplyHit();

    private IEnumerator AttackRoutine()
    {
        WaitForSeconds hitWait = new WaitForSeconds(_hitInterval);

        for (int i = 0; i < _hitsCount; i++)
        {
            ApplyHit();
            yield return hitWait;
        }

        _attackCoroutine = null;

        AttackCompleted?.Invoke();
    }
}