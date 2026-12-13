using System.Collections;
using UnityEngine;

[RequireComponent(typeof(IntervalDamager))]
public class Spikes : Trap
{
    private const float AttackDuration = 7f;

    private IntervalDamager _intervalDamager;
    private Coroutine _attackCoroutine;

    private void Awake()
    {
        _intervalDamager = GetComponent<IntervalDamager>();
    }

    protected override void OnActivate()
    {
        _attackCoroutine = StartCoroutine(AttackRoutine(AttackDuration));
    }

    protected override void OnTrapDisabled()
    {
        if (_attackCoroutine != null)
        {
            StopCoroutine(_attackCoroutine);
        }

        _attackCoroutine = null;
        _intervalDamager.StopAttack();
    }

    private IEnumerator AttackRoutine(float attackDuration)
    {
        WaitForSeconds attackWait = new WaitForSeconds(attackDuration);
        _intervalDamager.StartAttack();

        yield return attackWait;

        _intervalDamager.StopAttack();
        _attackCoroutine = null;

        CompleteActivation();
    }
}
