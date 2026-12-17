using System;
using UnityEngine;

public abstract class Trap : MonoBehaviour
{
    [SerializeField] private TargetDetectionArea _attackArea;
    [SerializeField] private TrapVisuals _visuals;
    [SerializeField] private float _cooldown = 15f;

    private float _cooldownRemaining;
    private bool _isBusy;

    public event Action<Trap> Died;

    protected bool IsBusy => _isBusy;
    protected TargetDetectionArea AttackArea => _attackArea;

    protected void NotifyDied()
    {
        Died?.Invoke(this);
    }

    private void OnEnable()
    {
        if (_attackArea == null) return;
        _attackArea.TargetEntered += OnTargetEntered;
        _attackArea.TargetExited += OnTargetExited;
        if (_attackArea.HasTargets) TryActivate();
    }

    private void Update()
    {
        if (_cooldownRemaining <= 0f) return;
        _cooldownRemaining = Mathf.Max(0f, _cooldownRemaining - Time.deltaTime);
        if (_visuals != null) _visuals.SetReloadProgress(1f - _cooldownRemaining / _cooldown);
        if (_cooldownRemaining <= Mathf.Epsilon) Reload();
    }

    private void OnDisable()
    {
        if (_attackArea != null)
        {
            _attackArea.TargetEntered -= OnTargetEntered;
            _attackArea.TargetExited -= OnTargetExited;
        }

        _cooldownRemaining = 0f;
        _isBusy = false;
        if (_visuals != null) _visuals.SetReloadProgress(0f);
        OnTrapDisabled();
    }

    public void Activate()
    {
        TryActivate();
    }

    protected abstract void OnActivate();
    protected virtual void OnTargetsEmpty() { }
    protected virtual void OnTrapDisabled() { }

    protected void CompleteActivation()
    {
        if (_isBusy == false || _cooldownRemaining > 0f) return;
        _cooldownRemaining = _cooldown;
        if (_visuals != null) _visuals.SetReloadProgress(0f);
    }

    protected void BeginActivation()
    {
        if (_isBusy || _cooldownRemaining > 0f) return;
        _isBusy = true;
        OnActivate();
    }

    private void OnTargetEntered(Collider2D target)
    {
        TryActivate();
    }

    private void OnTargetExited(Collider2D target)
    {
        if (_attackArea.HasTargets == false) OnTargetsEmpty();
    }

    private void TryActivate()
    {
        if (_isBusy || _cooldownRemaining > 0f) return;
        if (_attackArea == null) return;
        if (_attackArea.HasTargets == false) return;
        _isBusy = true;
        OnActivate();
    }

    private void Reload()
    {
        _isBusy = false;
        if (_attackArea != null && _attackArea.HasTargets) TryActivate();
    }
}