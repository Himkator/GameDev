using UnityEngine;
using System.Collections;

public class SceneMusic : MonoBehaviour
{
    public enum MusicType
    {
        Menu,
        Gameplay
    }

    [SerializeField] private MusicType musicType;

    private IEnumerator Start()
    {
        if (MusicManager.Instance == null)
        {
            Debug.LogError(
                "SceneMusic: Place a MusicManager in this scene."
            );
            yield break;
        }

        if (musicType == MusicType.Menu)
        {
            MusicManager.Instance.PlayMenuMusic();
            yield break;   
        }
        yield return null;
        LevelData level = LevelLoader.CurrentLevel;
        if (level != null && level.levelType == LevelType.Boss)
            MusicManager.Instance.PlayBossMusic();
        else
            MusicManager.Instance.PlayGameMusic();
    }
}
