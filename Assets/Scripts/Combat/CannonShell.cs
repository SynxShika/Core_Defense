using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class CannonShell : MonoBehaviour, IPoolable
{
    [SerializeField] private float speed = 9f;
    [SerializeField] private int damage = 2;
    [SerializeField] private float splashRadius = 1.5f;
    [SerializeField] private float lifetime = 2f;

    private Rigidbody2D _rb;
    private float _explodeTime;
    private bool _exploded;

    private void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
    }

    public void OnSpawned()
    {
        _exploded = false;
        _rb.SetVelocity(transform.up * speed);
        _explodeTime = Time.time + lifetime;
    }

    private void Update()
    {
        if (Time.time >= _explodeTime) Explode();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Enemy") || other.CompareTag("Wall"))
            Explode();
    }

    private void Explode()
    {
        if (_exploded) return;
        _exploded = true;

        foreach (Collider2D hit in Physics2D.OverlapCircleAll(transform.position, splashRadius))
        {
            if (hit.CompareTag("Enemy") && hit.TryGetComponent(out Health health))
                health.TakeDamage(damage);
        }

        Pooling.Despawn(gameObject);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = new Color(1f, 0.5f, 0f);
        Gizmos.DrawWireSphere(transform.position, splashRadius);
    }
}
