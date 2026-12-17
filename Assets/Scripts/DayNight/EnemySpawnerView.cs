using TMPro;
using UnityEngine;

public class EnemySpawnerView : MonoBehaviour
{
    [SerializeField] private SpriteRenderer _areaRenderer;
    [SerializeField] private SpriteRenderer _enemyRenderer;
    [SerializeField] private TextMeshPro _countText;
    [SerializeField] private EnemySpawner _spawner;

    private bool _isSubscribed;

    public EnemySpawner Spawner => _spawner;

    private void OnDisable()
    {
        Unsubscribe();
    }

    public void Bind()
    {
        Subscribe();
        SetAreaVisible(true);
    }

    public void ShowInitialCount(int count)
    {
        ShowCount(count);
    }

    private void Subscribe()
    {
        if (_isSubscribed)
            return;

        _isSubscribed = true;
        _spawner.Spawned += OnSpawned;
        _spawner.SpawnFinished += OnSpawnFinished;
    }

    private void Unsubscribe()
    {
        if (_isSubscribed == false)
            return;

        _isSubscribed = false;
        _spawner.Spawned -= OnSpawned;
        _spawner.SpawnFinished -= OnSpawnFinished;
    }

    private void OnSpawned(Enemy enemy)
    {
        ShowCount(_spawner.RemainingToSpawn);
    }

    private void OnSpawnFinished()
    {
        SetAreaVisible(false);
    }

    private void SetAreaVisible(bool isVisible)
    {
        if (_areaRenderer != null)
            _areaRenderer.gameObject.SetActive(isVisible);
    }

    private void ShowCount(int count)
    {
        _countText.text = count.ToString();
    }
}
