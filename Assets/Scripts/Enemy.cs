using UnityEngine;

public class Enemy : MonoBehaviour
{
    public Animator animator;
    HitFlash flash;

    void Awake() { flash = GetComponentInChildren<HitFlash>(); }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Bullet"))
        {
            Debug.Log("Hit by bullet");
            JuiceManager.EnemyDefeated(other.transform.position, flash, 1.2f);
            animator.SetBool("IsDead", true);
            gameObject.GetComponent<Collider2D>().enabled = false;
            gameObject.GetComponent<MovingPlatform>().isActive = false;
            PrefabPools.Release(gameObject);
            Destroy(gameObject, 1.5f);
        }
    }

    void OnCollisionEnter2D(Collision2D c)
    {
        if (c.gameObject.CompareTag("Player"))
            c.gameObject.GetComponent<Health>().TakeDamage(1);
    }
}
