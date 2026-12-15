using UnityEngine;

public class Projectile : MonoBehaviour
{
    [SerializeField] private float radius = 0.15f;
    [SerializeField] private float spinSpeed = 900f;
    [SerializeField] private LayerMask targetLayers;
    [SerializeField] private LayerMask blockingLayers;

    private Vector2 velocity;
    private float damage;
    private float lifeTimer;

    public void Launch(Vector2 direction, float speed, float damageAmount, float lifetime)
    {
        velocity = direction.normalized * speed;
        damage = damageAmount;
        lifeTimer = lifetime;
    }

    private void Update()
    {
        lifeTimer -= Time.deltaTime;
        if (lifeTimer <= 0f)
        {
            Destroy(gameObject);
            return;
        }

        Vector2 step = velocity * Time.deltaTime;
        RaycastHit2D[] hits = Physics2D.CircleCastAll(transform.position, radius, step.normalized, step.magnitude, targetLayers | blockingLayers);

        foreach (RaycastHit2D hit in hits)
        {
            if (hit.collider.isTrigger) continue;

            if (hit.collider.TryGetComponent(out IDamageable target) && IsInMask(hit.collider.gameObject.layer, targetLayers))
            {
                target.TakeDamage(damage);
            }

            Destroy(gameObject);
            return;
        }

        transform.position += (Vector3)step;
        transform.Rotate(0f, 0f, spinSpeed * Time.deltaTime);
    }

    private static bool IsInMask(int layer, LayerMask mask)
    {
        return (mask.value & (1 << layer)) != 0;
    }
}