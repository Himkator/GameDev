using System;
using UnityEngine;

public static class Loc
{
    public static event Action Changed;

    public static string Language { get; private set; } = "kk";

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void Load()
    {
        string saved = PlayerPrefs.GetString("lang", "");
        Language = IsValid(saved) ? saved : "kk";
    }

    public static void SetLanguage(string code)
    {
        if (!IsValid(code) || code == Language) return;
        Language = code;
        PlayerPrefs.SetString("lang", code);
        PlayerPrefs.Save();
        Changed?.Invoke();
    }

    public static string Get(string key) => LocTable.Get(key, Language);

    static bool IsValid(string code) => Array.IndexOf(LocTable.Languages, code) >= 0;
}