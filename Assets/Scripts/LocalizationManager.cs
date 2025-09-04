using System;
using System.Collections.Generic;
using UnityEngine;

public static class LocalizationManager
{
    public static string currentLanguage = "english";

    private static Dictionary<string, Dictionary<string, string>> texts;

    // Event wywo³ywany przy zmianie jêzyka
    public static event Action OnLanguageChanged;

    public static void Initialize(Dictionary<string, Dictionary<string, string>> data)
    {
        texts = data;
    }

    public static string GetText(string key)
    {
        if (texts != null && texts.ContainsKey(currentLanguage) && texts[currentLanguage].ContainsKey(key))
            return texts[currentLanguage][key];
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
