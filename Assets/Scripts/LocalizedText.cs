using TMPro;
using UnityEngine;

[RequireComponent(typeof(TMP_Text))]
public class LocalizedText : MonoBehaviour
{
    public string key;

    TMP_Text text;

    void Awake() { text = GetComponent<TMP_Text>(); }

    void OnEnable()
    {
        Loc.Changed += Refresh;
        Refresh();
    }

    void OnDisable() { Loc.Changed -= Refresh; }

    public void Refresh()
    {
        if (text == null) text = GetComponent<TMP_Text>();
        if (!string.IsNullOrEmpty(key)) text.text = Loc.Get(key);
    }
}