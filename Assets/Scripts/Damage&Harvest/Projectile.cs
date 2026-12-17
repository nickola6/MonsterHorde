using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class Projectile : Damager
{
    [SerializeField] private LayerMask _hitLayers;

    private Rigidbody2D _rigidbody;
    private bool _hasHit;

    private void Awake()
    {
        _rigidbody = GetComponent<Rigidbody2D>();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (_hasHit)
        {
            return;
        }

        if ((_hitLayers.value & (1 << other.gameObject.layer)) == 0)
        {
            return;
        }

        if (other.TryGetComponent<IDamageable>(out IDamageable target) == false)
        {
            return;
        }

        _hasHit = true;
        ApplyDamage(target);
        Destroy(gameObject);
    }

    public void Initialize(Vector2 direction, float speed, float damage)
    {
        _hasHit = false;
        SetDamage(damage);
        _rigidbody.velocity = direction.normalized * speed;
        transform.up = direction.normalized;
    }
}
