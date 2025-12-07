using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Localization.Settings;
public class LocaleSelector : MonoBehaviour
{
    [SerializeField] private Button languageButton;
    [Header("Locale Settings")]
    [SerializeField] private string[] languageCodes = { "pt", "en", "es" };
    [SerializeField] private Sprite[] languageIcons;
    private int currentLanguageIndex = 0;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        LoadSavedLanguage();
    }

    // Update is called once per frame
    void Update()
    {

    }
    public void ToggleLanguage()
    {
        currentLanguageIndex = (currentLanguageIndex + 1) % languageCodes.Length;
        SetLanguage(languageCodes[currentLanguageIndex]);
    }

    private void SetLanguage(string languageCode)
    {

        for (int i = 0; i < LocalizationSettings.AvailableLocales.Locales.Count; i++)
        {
            var locale = LocalizationSettings.AvailableLocales.Locales[i];
            if (locale.Identifier.Code == languageCode)
            {
                LocalizationSettings.SelectedLocale = locale;
                PlayerPrefs.SetString("SelectedLanguage", languageCode);
                PlayerPrefs.Save();
                ChangeLanguageIcon(languageCode);
                return;
            }
        }

    }
    private void LoadSavedLanguage()
    {
        string savedLanguage = PlayerPrefs.GetString("SelectedLanguage", "en");
        ChangeLanguageIcon(savedLanguage);
        for (int i = 0; i < languageCodes.Length; i++)
        {
            if (languageCodes[i] == savedLanguage)
            {
                currentLanguageIndex = i;
                SetLanguage(savedLanguage);
                break;
            }
        }
    }
    private void ChangeLanguageIcon(string languageCode)
    {
        switch (languageCode)
        {
            case "pt-BR":
                languageButton.image.sprite = languageIcons[0];
                break;
            case "en":
                languageButton.image.sprite = languageIcons[1];
                break;
            case "es":
                languageButton.image.sprite = languageIcons[2];
                break;
            default:
                break;
        }
    }
}
