using System;
using UnityEngine;

[RequireComponent(typeof(Health))]
[RequireComponent(typeof(Follower))]
public class Enemy : MonoBehaviour
{
    [SerializeField] private TargetDetectionArea _targetDetectionArea;
    [SerializeField] private MonoBehaviour _attackerComponent;

    private Health _health;
    private Follower _follower;
    private IAttacker _attacker;
    private Player _player;

    public event Action<Enemy> Died;

    public Health Health => _health;
    public Player Player => _player;

    private void Awake()
    {
        _health = GetComponent<Health>();
        _follower = GetComponent<Follower>();
        _attacker = _attackerComponent as IAttacker;

        if (_attacker == null)
            Debug.LogError("Assigned component must implement IAttacker.", this);
    }

    private void OnEnable()
    {
        _health.Died += OnDied;
        _targetDetectionArea.TargetEntered += OnTargetEntered;
        _targetDetectionArea.TargetExited += OnTargetExited;

        if (_targetDetectionArea.HasTargets)
            StartAttacking();
    }

    private void OnDisable()
    {
        _health.Died -= OnDied;
        _targetDetectionArea.TargetEntered -= OnTargetEntered;
        _targetDetectionArea.TargetExited -= OnTargetExited;
        _attacker.StopAttack();
    }

    public void Initialize(Player player)
    {
        _player = player;
        _follower.Initialize(player.transform);
    }

    private void OnTargetEntered(Collider2D target)
    {
        StartAttacking();
    }

    private void OnTargetExited(Collider2D target)
    {
        if (_targetDetectionArea.HasTargets)
            return;

        StopAttacking();
    }

    private void StartAttacking()
    {
        _follower.StopFollowing();
        _attacker.StartAttack();
    }

    private void StopAttacking()
    {
        _attacker.StopAttack();
        _follower.ResumeFollowing();
    }

    private void OnDied()
    {
        _follower.StopFollowing();
        _attacker.StopAttack();
        Died?.Invoke(this);
    }
}