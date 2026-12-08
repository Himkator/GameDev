using System;
using UnityEngine;
#if ADMOB_ENABLED
using GoogleMobileAds.Api;
using GoogleMobileAds.Common;
#endif

public class AdsManager : MonoBehaviour
{
    public static AdsManager Instance { get; private set; }

#if ADMOB_ENABLED
#if UNITY_ANDROID
    const string BannerId   = "ca-app-pub-3940256099942544/6300978111";
    const string InterId    = "ca-app-pub-3940256099942544/1033173712";
    const string RewardedId = "ca-app-pub-3940256099942544/5224354917";
#else
    const string BannerId   = "ca-app-pub-3940256099942544/2934735716";
    const string InterId    = "ca-app-pub-3940256099942544/4411468910";
    const string RewardedId = "ca-app-pub-3940256099942544/1712485313";
#endif
    const float InterCooldown = 180f; 

    RewardedAd rewarded;
    InterstitialAd inter;
    BannerView banner;
    bool initialized;
    bool bannerWanted;
    float lastFullScreenAd = -999f;
    Action afterInterstitial;
#endif

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Create()
    {
        if (Instance != null) return;
        var go = new GameObject("AdsManager");
        DontDestroyOnLoad(go);
        Instance = go.AddComponent<AdsManager>();
    }

    void Start()
    {
        ConsentFlow.Run(StartAds);
    }

    public static bool RewardReady
    {
        get
        {
#if ADMOB_ENABLED
            return Instance != null && Instance.rewarded != null && Instance.rewarded.CanShowAd();
#else
            return false;
#endif
        }
    }

    public static void ShowRewarded(Action giveReward)
    {
#if ADMOB_ENABLED
        if (!RewardReady) return;
        Instance.lastFullScreenAd = Time.realtimeSinceStartup;
        Instance.rewarded.Show(reward =>
        {
            // the ONLY place that gives the reward
            MobileAdsEventExecutor.ExecuteInUpdate(giveReward);
        });
#endif
    }

    public static void ShowInterstitialThen(Action next)
    {
#if ADMOB_ENABLED
        if (Instance != null) { Instance.TryShowInterstitial(next); return; }
#endif
        next?.Invoke();
    }

    public static void ShowBanner()
    {
#if ADMOB_ENABLED
        if (Instance == null) return;
        Instance.bannerWanted = true;
        if (Instance.initialized) Instance.CreateBanner();
#endif
    }

    public static void HideBanner()
    {
#if ADMOB_ENABLED
        if (Instance == null) return;
        Instance.bannerWanted = false;
        Instance.DestroyBanner();
#endif
    }

    void StartAds()
    {
#if ADMOB_ENABLED
        if (initialized) return;
        MobileAds.Initialize((InitializationStatus status) =>
        {
            MobileAdsEventExecutor.ExecuteInUpdate(() =>
            {
                initialized = true;
                LoadRewarded();
                LoadInterstitial();
                if (bannerWanted) CreateBanner();
            });
        });
#endif
    }

#if ADMOB_ENABLED

    void LoadRewarded()
    {
        if (rewarded != null) { rewarded.Destroy(); rewarded = null; }

        RewardedAd.Load(RewardedId, new AdRequest(), (RewardedAd ad, LoadAdError error) =>
        {
            if (error != null || ad == null) { Debug.LogWarning("Rewarded not loaded: " + error); return; }
            rewarded = ad;
            ad.OnAdFullScreenContentOpened += () => MobileAdsEventExecutor.ExecuteInUpdate(() => AudioListener.pause = true);
            ad.OnAdFullScreenContentClosed += () => MobileAdsEventExecutor.ExecuteInUpdate(() =>
            {
                AudioListener.pause = false;
                LoadRewarded();
            });
        });
    }


    void LoadInterstitial()
    {
        if (inter != null) { inter.Destroy(); inter = null; }

        InterstitialAd.Load(InterId, new AdRequest(), (InterstitialAd ad, LoadAdError error) =>
        {
            if (error != null || ad == null) { Debug.LogWarning("Interstitial not loaded: " + error); return; }
            inter = ad;
            ad.OnAdFullScreenContentOpened += () => MobileAdsEventExecutor.ExecuteInUpdate(() => AudioListener.pause = true);
            ad.OnAdFullScreenContentClosed += () => MobileAdsEventExecutor.ExecuteInUpdate(FinishInterstitial);
            ad.OnAdFullScreenContentFailed += (AdError e) => MobileAdsEventExecutor.ExecuteInUpdate(FinishInterstitial);
        });
    }

    void TryShowInterstitial(Action next)
    {
        bool cooledDown = Time.realtimeSinceStartup - lastFullScreenAd >= InterCooldown;
        if (cooledDown && inter != null && inter.CanShowAd())
        {
            lastFullScreenAd = Time.realtimeSinceStartup;
            afterInterstitial = next;
            inter.Show();
        }
        else
        {
            next?.Invoke();
        }
    }

    void FinishInterstitial()
    {
        AudioListener.pause = false;
        LoadInterstitial();
        Action next = afterInterstitial;
        afterInterstitial = null;
        next?.Invoke();
    }


    void CreateBanner()
    {
        DestroyBanner();
        banner = new BannerView(BannerId, AdSize.Banner, AdPosition.Bottom);
        banner.LoadAd(new AdRequest());
    }

    void DestroyBanner()
    {
        if (banner == null) return;
        banner.Destroy();
        banner = null;
    }
#endif
}