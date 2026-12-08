
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class LevelSelectButton : MonoBehaviour
{
    [Header("Level")]
    [SerializeField] private int levelIndex;

    [Header("UI")]
    [SerializeField] private Button button;
    [SerializeField] private TextMeshProUGUI starsText;
    [SerializeField] private GameObject lockIcon;
    [SerializeField] private Image[] starImages;
    [SerializeField] private Color starOn = new Color(1f, 0.8f, 0.24f, 1f); 
    [SerializeField] private Color starOff = new Color(0.27f, 0.27f, 0.39f, 0.67f);

    private void Start()
    {
        if (button == null)
            button = GetComponent<Button>();

        if (starImages == null || starImages.Length == 0)
        {
            Transform stars = transform.Find("Stars");
            if (stars != null)
                starImages = stars.GetComponentsInChildren<Image>(true);
        }

        button.onClick.AddListener(PlayLevel);

        Refresh();
    }

    public void Refresh()
    {
        if (SaveManager.Instance == null)
        {
            Debug.LogError("SaveManager missing!");
            return;
        }

        int levelNumber = levelIndex + 1;

        bool unlocked =
            SaveManager.Instance.IsLevelUnlocked(levelNumber);

        button.interactable = unlocked;

        if (lockIcon != null)
            lockIcon.SetActive(!unlocked);

        int stars =
            SaveManager.Instance.GetBestStars(levelNumber);

        if (starsText != null)
            starsText.text = stars + " / 3 ★";
        
        if (starImages != null)
        {
            for (int i = 0; i < starImages.Length; i++)
            {
                if (starImages[i] == null) continue;
                starImages[i].enabled = unlocked;
                starImages[i].color = i < stars ? starOn : starOff;
            }
        }
    }

    public void PlayLevel()
    {
        int levelNumber = levelIndex + 1;

        if (!SaveManager.Instance.IsLevelUnlocked(levelNumber))
            return;

        GameSession.levelIndex = levelIndex;

        Time.timeScale = 1f;

        SceneManager.LoadScene("Game");
    }
}
