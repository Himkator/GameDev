using System;
using System.Collections.Generic;
using UnityEngine;
#if ADMOB_ENABLED
using GoogleMobileAds.Ump.Api;
#endif

public static class ConsentFlow
{
    public const bool DebugAsEea = false;
    public const string TestDeviceId = "";

    public static void Run(Action onCanRequestAds)
    {
#if ADMOB_ENABLED && !UNITY_EDITOR
        var parameters = new ConsentRequestParameters();
        if (DebugAsEea && !string.IsNullOrEmpty(TestDeviceId))
        {
            parameters.ConsentDebugSettings = new ConsentDebugSettings
            {
                DebugGeography = DebugGeography.EEA,
                TestDeviceHashedIds = new List<string> { TestDeviceId }
            };
        }

        ConsentInformation.Update(parameters, (FormError updateError) =>
        {
            if (updateError != null)
            {
                Debug.LogWarning("Consent update failed: " + updateError.Message);   // no ads this launch
                return;
            }

            ConsentForm.LoadAndShowConsentFormIfRequired((FormError formError) =>
            {
                if (formError != null) Debug.LogWarning("Consent form: " + formError.Message);
                if (ConsentInformation.CanRequestAds()) onCanRequestAds?.Invoke();
            });
        });
#else
        onCanRequestAds?.Invoke();
#endif
    }

    public static bool PrivacyOptionsRequired
    {
        get
        {
#if ADMOB_ENABLED && !UNITY_EDITOR
            return ConsentInformation.PrivacyOptionsRequirementStatus == PrivacyOptionsRequirementStatus.Required;
#else
            return false;
#endif
        }
    }

    public static void ShowPrivacyOptions()
    {
#if ADMOB_ENABLED && !UNITY_EDITOR
        ConsentForm.ShowPrivacyOptionsForm((FormError error) =>
        {
            if (error != null) Debug.LogWarning("Privacy options: " + error.Message);
        });
#endif
    }
}