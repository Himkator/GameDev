using UnityEngine;

public class BannerOnScene : MonoBehaviour
{
    void Start() { AdsManager.ShowBanner(); }
    void OnDestroy() { AdsManager.HideBanner(); }
}