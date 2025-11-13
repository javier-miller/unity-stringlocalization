using SparkyGames.StringLocalization;
using UnityEngine;

/// <summary>
/// Localization Auto Init
/// </summary>
public static class LocalizationAutoInit
{
    private const string LOCALIZATION_CULTURE = "LOC_CULTURE";

    /// <summary>
    /// Initializes this instance.
    /// </summary>
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static async void Init() 
    {
        var result = await StringLocalizationInstaller.UpdateFilesAsync();
        var culture = PlayerPrefs.GetString(LOCALIZATION_CULTURE, result.CultureDefault);

        var values = StringLocalizationInstaller.LoadStringValues(culture);

        StringLocalizationManager.LoadStringValues(values);

        //PlayerPrefs.SetInt(PlayerPrefInstalledVersion, manifestSource.version);
        //PlayerPrefs.Save();
    }
}
