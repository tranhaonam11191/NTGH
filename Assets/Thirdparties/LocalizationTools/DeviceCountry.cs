using System;
using System.Globalization;
#if UNITY_IOS && !UNITY_EDITOR
using System.Runtime.InteropServices;
#endif
using UnityEngine;

/// <summary>
/// Reads the device's country as an upper-case ISO 3166-1 alpha-2 code ("VN", "TH"...), or null.
/// Android: SIM country, then mobile network country, then the locale's region.
/// iOS: the region in Settings (Plugins/iOS/NTGHDeviceCountry.mm).
/// Editor / other: the OS region; in the Editor, NTGH > Localization > Simulate Country overrides it.
/// No permission and no network call is needed.
/// </summary>
public static class DeviceCountry
{
#if UNITY_EDITOR
    public const string EditorOverrideKey = "NTGH_SimulatedCountry";
#endif

#if UNITY_IOS && !UNITY_EDITOR
    [DllImport("__Internal")]
    static extern string _NTGHGetCountryCode();
#endif

    public static string GetCountryCode()
    {
        string code = null;
        try
        {
            code = ReadPlatformCountry();
        }
        catch (Exception e)
        {
            Debug.LogWarning("[DeviceCountry] " + e.Message);
        }

        if (!IsValidCode(code))
            code = ReadOsRegion();

        return IsValidCode(code) ? code.ToUpperInvariant() : null;
    }

    static string ReadPlatformCountry()
    {
#if UNITY_EDITOR
        string simulated = UnityEditor.EditorPrefs.GetString(EditorOverrideKey, string.Empty);
        return string.IsNullOrEmpty(simulated) ? null : simulated;
#elif UNITY_ANDROID
        using (var player = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
        using (var activity = player.GetStatic<AndroidJavaObject>("currentActivity"))
        {
            if (activity != null)
            {
                using (var telephony = activity.Call<AndroidJavaObject>("getSystemService", "phone"))
                {
                    if (telephony != null)
                    {
                        string sim = telephony.Call<string>("getSimCountryIso");
                        if (IsValidCode(sim))
                            return sim;

                        string network = telephony.Call<string>("getNetworkCountryIso");
                        if (IsValidCode(network))
                            return network;
                    }
                }
            }
        }

        using (var localeClass = new AndroidJavaClass("java.util.Locale"))
        using (var locale = localeClass.CallStatic<AndroidJavaObject>("getDefault"))
        {
            return locale != null ? locale.Call<string>("getCountry") : null;
        }
#elif UNITY_IOS
        return _NTGHGetCountryCode();
#else
        return null;
#endif
    }

    static string ReadOsRegion()
    {
        try
        {
            return RegionInfo.CurrentRegion.TwoLetterISORegionName;
        }
        catch (Exception)
        {
            return null;
        }
    }

    static bool IsValidCode(string code)
    {
        if (string.IsNullOrEmpty(code) || code.Length != 2)
            return false;

        // "IV" is the invariant culture's region, i.e. no region set.
        if (string.Equals(code, "IV", StringComparison.OrdinalIgnoreCase))
            return false;

        return char.IsLetter(code[0]) && char.IsLetter(code[1]);
    }
}
