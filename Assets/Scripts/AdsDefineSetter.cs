#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.Build;

[InitializeOnLoad]
public static class AdsDefineSetter
{
    const string Define = "ADMOB_ENABLED";

    static AdsDefineSetter()
    {
        bool pluginPresent = false;
        foreach (var assembly in AppDomain.CurrentDomain.GetAssemblies())
        {
            if (assembly.GetType("GoogleMobileAds.Api.MobileAds", false) != null)
            {
                pluginPresent = true;
                break;
            }
        }

        Apply(NamedBuildTarget.Android, pluginPresent);
        Apply(NamedBuildTarget.Standalone, pluginPresent);
        Apply(NamedBuildTarget.iOS, pluginPresent);
    }

    static void Apply(NamedBuildTarget target, bool wanted)
    {
        string current = PlayerSettings.GetScriptingDefineSymbols(target);
        var symbols = new List<string>(current.Split(new[] { ';' }, StringSplitOptions.RemoveEmptyEntries));
        bool has = symbols.Contains(Define);

        if (wanted && !has) symbols.Add(Define);
        else if (!wanted && has) symbols.Remove(Define);
        else return;

        PlayerSettings.SetScriptingDefineSymbols(target, string.Join(";", symbols));
    }
}
#endif