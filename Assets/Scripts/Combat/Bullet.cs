using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class Bullet : MonoBehaviour, IPoolable
{
    [SerializeField] private float speed = 15f;
    [SerializeField] private int damage = 1;
    [SerializeField] private float lifetime = 2f;
    [SerializeField] private string targetTag = "Enemy";

    private Rigidbody2D _rb;
    private float _despawnTime;

    private void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
    }

    public void OnSpawned()
    {
        _rb.SetVelocity(transform.up * speed);
        _despawnTime = Time.time + lifetime;
    }

    private void Update()
    {
        if (Time.time >= _despawnTime) Pooling.Despawn(gameObject);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag(targetTag))
        {
            if (other.TryGetComponent(out Health health))
                health.TakeDamage(damage);
            Pooling.Despawn(gameObject);
        }
        else if (other.CompareTag("Wall"))
        {
            Pooling.Despawn(gameObject);
        }
    }
}
