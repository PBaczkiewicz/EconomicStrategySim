using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using UnityEngine;
public static class LocalizationManager
{
    public static string currentLanguage = "PL";
    public static string fallbackLanguage = "ENG";

    static bool translationLoaded = false;

    private static Dictionary<string, Dictionary<string, string>> localizationTexts;

    // Event wywo³ywany przy zmianie jêzyka
    public static event Action OnLanguageChanged;

    static void LoadTranslations()
    {
        TextAsset jsonFile = Resources.Load<TextAsset>("localization");

        if (jsonFile == null)
        {
            Debug.LogError("Nie znaleziono pliku Translations.json w Resources!");
            return;
        }

        localizationTexts = JsonConvert.DeserializeObject<Dictionary<string, Dictionary<string, string>>>(jsonFile.text);
;
    }


    public static string GetText(string key)
    {
        if (!translationLoaded)
        {
            LoadTranslations();
            translationLoaded = true;
        }
        if (localizationTexts != null && localizationTexts.ContainsKey(currentLanguage))
        {
            if (localizationTexts[currentLanguage].ContainsKey(key))
                return localizationTexts[currentLanguage][key];
            else if (localizationTexts.ContainsKey(fallbackLanguage) && localizationTexts[fallbackLanguage].ContainsKey(key))
                return localizationTexts[fallbackLanguage][key];
        }
        return key; // fallback
    }

    public static void SetLanguage(string newLanguage)
    {
        if (newLanguage != currentLanguage)
        {
            currentLanguage = newLanguage;
            OnLanguageChanged?.Invoke(); // powiadom subskrybentów
        }
    }
}
