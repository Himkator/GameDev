using UnityEngine;

public class Bullet : MonoBehaviour
{
    [SerializeField] private PlayerStats playerStats;
    private float Speed = 12f;
    private float Life = 3f;

    Rigidbody2D rb;
    float timer;

    void Awake() { rb = GetComponent<Rigidbody2D>(); }

    void OnEnable()
    {
        timer = Life;
        rb.linearVelocity = transform.right * Speed;
    }

    void Update()
    {
        timer -= Time.deltaTime;
        if (timer <= 0f) PrefabPools.Release(gameObject);
    }
}
