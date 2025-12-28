using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;
using UnityEngine.InputSystem;
using System.Collections;

public class LanguageSpriteSwitcher : MonoBehaviour
{
    private int currentLocaleIndex;

    void Start()
    {
        StartCoroutine(Init());
    }

    IEnumerator Init()
    {
        // Đợi localization init xong
        yield return LocalizationSettings.InitializationOperation;

        currentLocaleIndex =
            LocalizationSettings.AvailableLocales.Locales
            .IndexOf(LocalizationSettings.SelectedLocale);
    }

    void Update()
    {
        if (Keyboard.current.lKey.wasPressedThisFrame)
        {
            ToggleLanguage();
        }
    }

    void ToggleLanguage()
    {
        var locales = LocalizationSettings.AvailableLocales.Locales;
        if (locales == null || locales.Count < 2)
            return;

        currentLocaleIndex++;
        if (currentLocaleIndex >= locales.Count)
            currentLocaleIndex = 0;

        LocalizationSettings.SelectedLocale = locales[currentLocaleIndex];

        Debug.Log("Language switched to: " +
            LocalizationSettings.SelectedLocale.Identifier.Code);
    }
}
