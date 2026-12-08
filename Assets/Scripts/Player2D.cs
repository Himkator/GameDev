using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.SceneManagement; 
using TMPro;
using UnityEngine.UI;


public class Player2D : MonoBehaviour
{
    public PlayerStats playerStats;
    public BossStats bossStats;
    public TextMeshProUGUI coinText;
    public GameObject winPanel;
    public Animator animator;
    public Animator portalAnimator;
    public GameObject portal;
    public GameObject settingsPanel;

    private bool onGround;
    private int coins;
    private int coinsTotal;
    private SpriteRenderer sr;
    private float speed;
    private float jumpForce;
    private bool coinsConfigured;
    private StarTimer starTimer;
    private bool levelSaved;
    private bool isDying = false;
    private Vector3 lastSafePosition;
    private readonly List<Vector3> safeSpots = new List<Vector3>();
    private float groundedUntil;
    private float nextSpotTime;
    private float fallX;



    private Rigidbody2D rb;

    void Start()
    {
        if (!coinsConfigured)
        {
            coinsTotal = GameObject.FindGameObjectsWithTag("Coin").Length;
        }

        UpdateCoinText();

        speed = playerStats.speed;
        jumpForce = playerStats.jumpForce;
        starTimer = GetComponent<StarTimer>();
        lastSafePosition = transform.position;
    }

    void OnEnable()  { Loc.Changed += UpdateCoinText; }
    void OnDisable() { Loc.Changed -= UpdateCoinText; }

    void UpdateCoinText()
    {
        if (coinText != null)
            coinText.text = Loc.Get("lbl_coins") + ": " + coins + " / " + coinsTotal;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Coin"))
        {
            JuiceManager.Pickup(other.transform.position);
            Destroy(other.gameObject);
            coins++;
            MusicManager.Instance.PlayPickup();
            UpdateCoinText();
            Debug.Log("Coins: " + coins + " / " + coinsTotal);

            if (coins >= coinsTotal){
                portalAnimator.SetTrigger("OpenPortal");
                portal.SetActive(true);
            }
        }

        if (other.CompareTag("Fire"))
        {
            gameObject.GetComponent<Health>().TakeDamage(playerStats.fireDamage);
        }

        if (other.CompareTag("Exit"))
        {
            Debug.Log(coins + " / " + coinsTotal);
            if (coins >= coinsTotal && !levelSaved)
            {
                levelSaved = true;
                MusicManager.Instance.PlayWin();

                LevelData level = LevelLoader.CurrentLevel;

                int earnedStars = starTimer.FinishLevel();

                SaveManager.Instance.CompleteLevel(
                    level.levelNumber,
                    earnedStars,
                    starTimer.ElapsedTime
                );  
                JuiceManager.Win(portal != null ? portal.transform.position : transform.position);
                winPanel.SetActive(true);
            }
            else
                Debug.Log("Collect all coins first! " + coins + " / " + coinsTotal);
        }

        if (other.CompareTag("BossBullet"))
        {
            gameObject.GetComponent<Health>().TakeDamage(bossStats.damage);
        }
    }

    public void clickRestart()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    
    public void nextLevel()
    {
        int nextIndex = GameSession.levelIndex + 1;

        if (nextIndex >= GameSession.levelCount)
        {
            Debug.Log("All levels completed!");
            Time.timeScale = 1f;
            SceneManager.LoadScene("WinScene");
            return;
        }

        if (SaveManager.Instance == null)
        {
            Debug.LogError("SaveManager is missing!");
            return;
        }

        if (!SaveManager.Instance.IsLevelUnlocked(nextIndex + 1))
        {
            Debug.LogWarning("Next level is locked!");
            return;
        }

        GameSession.levelIndex = nextIndex;

        Time.timeScale = 1f;

        Debug.Log("Loading Level " + (nextIndex + 1));

        AdsManager.ShowInterstitialThen(() => SceneManager.LoadScene("Game"));
    }


    public void backToMenu()
    {
        SceneManager.LoadScene(0);
    }

    public void clickSettings()
    {
        settingsPanel.SetActive(true);
        JuiceManager.CancelHitStop();
        MusicManager.Instance?.SetPaused(true);
        Time.timeScale = 0f;
    }

    public void closeSettings()
    {
        settingsPanel.SetActive(false);
        MusicManager.Instance?.SetPaused(false);
        Time.timeScale = 1f;
    }

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        if (transform.position.y < playerStats.fallPoint)
        {
            if (!isDying)
            {
                StartCoroutine(DieAndRestart());
            }
        } else if (!isDying && Time.time < groundedUntil && Time.time >= nextSpotTime)
        {
            nextSpotTime = Time.time + 0.25f;
            safeSpots.Add(transform.position);
            if (safeSpots.Count > 16) safeSpots.RemoveAt(0);
        }
    }

    public void ConfigureCoins(int required)
    {
        coinsConfigured = true;

        coinsTotal = Mathf.Max(0, required);
        coins = 0;

        if (coinText != null)
        {
            coinText.text = "Coins: 0 / " + coinsTotal;
        }
    }

    private IEnumerator DieAndRestart()
    {
        isDying = true;
        fallX = transform.position.x;
        MusicManager.Instance.PlayLose();
        yield return new WaitForSecondsRealtime(0.8f);
        if (!DeathScreen.Show(ReviveFromFall))
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    void ReviveFromFall()
    {
        Vector3 target = lastSafePosition;
        for (int i = safeSpots.Count - 1; i >= 0; i--)
        {
            if (Mathf.Abs(safeSpots[i].x - fallX) >= 3f)
            {
                target = safeSpots[i];
                break;
            }
        }

        Debug.Log("Revive after fall at " + target);
        transform.position = target + Vector3.up * 0.3f;
        if (rb != null) rb.linearVelocity = Vector2.zero;
        isDying = false;
        GetComponent<Health>().Revive();
    }

    void OnCollisionStay2D(Collision2D c)
    {
        if (!c.gameObject.CompareTag("Ground")) return;
        for (int i = 0; i < c.contactCount; i++)
        {
            if (c.GetContact(i).normal.y > 0.7f)
            {
                groundedUntil = Time.time + 0.1f;
                return;
            }
        }
    }
}
