using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Health))]
[RequireComponent(typeof(AutoRangedDamager))]
public class Player : MonoBehaviour
{
    [SerializeField] private HarvestArea _harvestableArea;

    private Health _health;

    public IDamageable Health => _health;
    public IReadOnlyCollection<Resource> Resources => _harvestableArea.Targets;

    private void Awake()
    {
        _health = GetComponent<Health>();
    }
}