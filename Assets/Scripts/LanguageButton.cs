using UnityEngine;

public class LanguageButton : MonoBehaviour
{
    public string code = "en";

    public void Apply()
    {
        Loc.SetLanguage(code);
        MusicManager.Instance?.PlayClick();
    }
}