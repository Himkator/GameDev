using UnityEngine;
using System.Collections;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Health : MonoBehaviour
{
    public PlayerStats playerStats;
    public Image[] hearts;
    private int hp;
    private int maxHp;
    private bool isDying = false;


    void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        hp = playerStats.hp;
        maxHp = playerStats.maxHp;
    }

    void Start()
    {
        UpdateHearts();
    }

    bool invincible;
    SpriteRenderer sr;

    IEnumerator Invincibility()
    {
        invincible = true;
        for (int i = 0; i < 10; i++) 
        {
            sr.enabled = !sr.enabled; 
            yield return new WaitForSeconds(0.2f); 
        }
        sr.enabled = true;
        invincible = false;
    }

    public void TakeDamage(int dmg)
    {
        if (invincible) return;
        hp -= dmg;
        UpdateHearts();
        StartCoroutine(Invincibility());
        MusicManager.Instance.PlayHit();
        if (hp <= 0 && !isDying) StartCoroutine(DieAndRestart());
    }

    public void Heal(int amount) { 
        if (hp >= maxHp) return;
        hp += amount; 
        UpdateHearts();
        MusicManager.Instance.PlayHeal();
    }

    void UpdateHearts()
    {
        for (int i = 0; i < hearts.Length; i++)
        {
            hearts[i].color = i < hp ? Color.white : new Color(1, 1, 1, 0.2f);
        }
    }

    void GameOver()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    private IEnumerator DieAndRestart()
    {
        isDying = true;
        MusicManager.Instance.PlayLose();
        yield return new WaitForSecondsRealtime(0.8f);
        GameOver();
    }
}
