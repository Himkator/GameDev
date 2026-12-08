using UnityEngine;

public class PrivacyLink : MonoBehaviour
{
    public const string PolicyUrl = "https://himkator.github.io/GameDev/privacy.html";

    public void OpenPolicy() { Application.OpenURL(PolicyUrl); }

    public void OpenPrivacyOptions() { ConsentFlow.ShowPrivacyOptions(); }
}