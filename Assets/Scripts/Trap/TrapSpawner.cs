using UnityEngine;

public class TrapSpawner : MonoBehaviour
{
    public void Spawn(Trap prefab, Transform spawnPoint)
    {
        Trap instance = Instantiate(
            prefab,
            spawnPoint.position,
            spawnPoint.rotation);

        instance.Activate();
    }
}
