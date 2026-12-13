using UnityEngine;

public abstract class Damager : MonoBehaviour
{
    [SerializeField] private float _damage = 5f;

    public float Damage => _damage;

    public void ApplyDamage(IDamageable target)
    {
        if (target == null || _damage <= 0f)
        {
            return;
        }

        target.TakeDamage(_damage);
    }

    public void SetDamage(float damage)
    {
        _damage = Mathf.Max(0f, damage);
    }
}
