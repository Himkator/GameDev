using UnityEngine;

public class Shooter : MonoBehaviour
{
    public PlayerStats playerStats;
    public GameObject bulletPrefab;
    float nextShot;

    private SpriteRenderer sr;
    private float cooldown;

    void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        cooldown = playerStats.cooldown;
    }

    public void Shoot()
    {
        if (Time.time < nextShot) return;
        nextShot = Time.time + cooldown;
        Quaternion rot = sr.flipX ? Quaternion.Euler(0, 0, 180) : Quaternion.identity;
        PrefabPools.Get(bulletPrefab, transform.position, rot);
        MusicManager.Instance?.PlayShoot();
    }
}
