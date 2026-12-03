using UnityEngine;
using System.Collections;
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



    private Rigidbody2D rb;

    void Start()
    {
        if (!coinsConfigured)
        {
            coinsTotal = GameObject.FindGameObjectsWithTag("Coin").Length;
        }

        if (coinText != null)
        {
            coinText.text = "Coins: " + coins + " / " + coinsTotal;
        }
        speed = playerStats.speed;
        jumpForce = playerStats.jumpForce;
        starTimer = GetComponent<StarTimer>();
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Coin"))
        {
            JuiceManager.Pickup(other.transform.position);
            Destroy(other.gameObject);
            coins++;
            MusicManager.Instance.PlayPickup();
            if (coinText != null)
            {
                coinText.text = "Coins: " + coins + " / " + coinsTotal;
            }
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

        SceneManager.LoadScene("Game");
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
        MusicManager.Instance.PlayLose();
        yield return new WaitForSecondsRealtime(0.8f);
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
