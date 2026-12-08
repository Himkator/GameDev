using System;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class DeathScreen : MonoBehaviour
{
    public static DeathScreen Instance { get; private set; }

    [SerializeField] GameObject panel;
    [SerializeField] Button extraLifeButton;

    Action revive;

    void Awake()
    {
        Instance = this;
        if (panel != null) panel.SetActive(false);
    }

    void OnDestroy() { if (Instance == this) Instance = null; }

    public static bool Show(Action reviveAction)
    {
        if (Instance == null || Instance.panel == null) return false;
        Instance.Open(reviveAction);
        return true;
    }

    void Open(Action reviveAction)
    {
        revive = reviveAction;
        panel.SetActive(true);
        Time.timeScale = 0f;
        MusicManager.Instance?.SetPaused(true);
    }

    void Update()
    {
        if (panel != null && panel.activeSelf && extraLifeButton != null)
            extraLifeButton.gameObject.SetActive(AdsManager.RewardReady);
    }

    public void OnExtraLife()
    {
        AdsManager.ShowRewarded(() =>
        {
            Close();
            revive?.Invoke();
        });
    }

    public void OnRestart()
    {
        Close();
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void OnMenu()
    {
        Close();
        SceneManager.LoadScene(0);
    }

    void Close()
    {
        panel.SetActive(false);
        Time.timeScale = 1f;
        MusicManager.Instance?.SetPaused(false);
    }
}