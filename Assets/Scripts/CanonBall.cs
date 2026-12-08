using UnityEngine;

public class CannonBall : MonoBehaviour
{
    public CanonStats canonStats;
    private float timer;
    [SerializeField] GameObject impactEffect;

    int damage;
    LayerMask obstacleMask;

    public void Init(Vector2 direction, float speed, int dmg, LayerMask obstacles)
    {
        damage = dmg;
        obstacleMask = obstacles;
        var rb = GetComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Kinematic;
        rb.gravityScale = 0f;
        rb.linearVelocity = direction.normalized * speed;
        timer = canonStats.lifetime;
    }

    void Update()
    {
        timer -= Time.deltaTime;
        if (timer <= 0f) PrefabPools.Release(gameObject);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.GetComponentInParent<Health>() is Health target)
        {
            target.TakeDamage(damage);
            Remove();
        }
        else if (((1 << other.gameObject.layer) & obstacleMask) != 0)
        {
            Remove();
        }
    }

    void Remove()
    {
        if (impactEffect) PrefabPools.PlayFx(impactEffect, transform.position);
        PrefabPools.Release(gameObject);
    }
}