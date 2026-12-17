using UnityEngine;

[RequireComponent(typeof(BoxCollider2D))]
public class TrapCraftingPoint : MonoBehaviour
{
    [SerializeField] private TrapCrafter _crafter;
    [SerializeField] private TrapCraftingView _craftingView;
    [SerializeField] private TrapConfigSO _config;
    [SerializeField] private TrapSpawner _trapSpawner;

    private BoxCollider2D _collider;
    private Trap _builtTrap;
    private bool _isBuilt;

    private void Awake()
    {
        _collider = GetComponent<BoxCollider2D>();
        _collider.isTrigger = true;
    }

    private void OnDisable()
    {
        if (_builtTrap != null)
            return;

        _crafter.Cancel(this);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (_builtTrap != null)
            return;

        _crafter.StartCrafting(this, _config, other);
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        _crafter.StopCrafting(this, other);
    }

    private void OnDestroy()
    {
        if (_builtTrap != null)
            _builtTrap.Died -= OnTrapDied;

        _builtTrap = null;
    }

    public void SetProgress(float progress)
    {
        if (_craftingView != null)
            _craftingView.SetProgress(progress);
    }

    public void ResetProgress()
    {
        if (_craftingView != null)
            _craftingView.HideProgress();
    }

    public void Complete(Trap trap)
    {
        _isBuilt = true;
        _builtTrap = trap;
        _builtTrap.Died += OnTrapDied;
        _collider.enabled = false;

        if (_craftingView != null)
            _craftingView.HideVisuals();
    }

    public void Restore()
    {
        if (_isBuilt == false || _builtTrap != null)
            return;

        Trap trap = _trapSpawner.Spawn(_config.Prefab, transform);
        _builtTrap = trap;
        _builtTrap.Died += OnTrapDied;
        _collider.enabled = false;

        if (_craftingView != null)
            _craftingView.HideVisuals();
    }

    private void OnTrapDied(Trap trap)
    {
        trap.Died -= OnTrapDied;
        _builtTrap = null;
        _collider.enabled = true;

        if (_craftingView != null)
            _craftingView.ShowVisuals();
    }
}
