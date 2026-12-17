using UnityEngine;

public class TrapSpawner : MonoBehaviour
{
    public Trap Spawn(Trap prefab, Transform spawnPoint)
    {
        Trap instance = Instantiate(
            prefab,
            spawnPoint.position,
            spawnPoint.rotation);

        instance.Activate();

        return instance;
    }
}
