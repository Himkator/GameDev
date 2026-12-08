using UnityEngine;

public class Boss : MonoBehaviour
{
    public BossStats bossStats;
    public PlayerStats playerStats;
    public BossHealthBar bar;
    public Animator portalAnimator;
    public Animator animator;
    public GameObject portal;
    public int CurrentHp { get { return hp; } }
    private int maxHp;
    private int hp;

    HitFlash flash;

    void Start()
    {
        flash = GetComponentInChildren<HitFlash>();
        maxHp = bossStats.maxHp;
        hp = maxHp;
        bar.SetValue(1f);
        Debug.Log("Boss HP: " + hp);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Bullet"))
        {
            JuiceManager.EnemyHit(other.transform.position, flash);
            TakeDamage(playerStats.gunDamage);
            PrefabPools.Release(other.gameObject);
        }
    }

    public void TakeDamage(int dmg)
    {
        hp = Mathf.Max(hp - dmg, 0);
        bar.SetValue((float)hp / maxHp);

        if (hp <= 0) Die();
    }

    void Die()
    {
        JuiceManager.EnemyDefeated(transform.position + Vector3.up * 0.5f, flash, 0.6f);
        portal.SetActive(true);
        animator.SetBool("isDead", true);
        portalAnimator.SetTrigger("OpenPortal");
        bar.gameObject.SetActive(false);
        Destroy(gameObject, 0.6f);
    }
}
