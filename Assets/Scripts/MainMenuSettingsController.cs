using TMPro;
using UnityEngine;
using UnityEngine.UI;

public sealed class MainMenuSettingsController : MonoBehaviour
{
    private static readonly Vector2Int[] Resolutions = {new Vector2Int(960, 540), new Vector2Int(1280, 720), new Vector2Int(1920, 1080)};

    [SerializeField] private GameObject settingsPopup;
    [SerializeField] private TMP_Text resolutionValue;
    [SerializeField] private TMP_Text screenModeValue;
    [SerializeField] private CanvasGroup resolutionGroup;
    [SerializeField] private GameObject soundPage;
    [SerializeField] private GameObject displayPage;
    [SerializeField] private GameObject languagePage;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]

    private static void RestoreDisplaySettings()
    {
        if (Application.isEditor || !PlayerPrefs.HasKey("DisplayResolutionIndex")) return;
        ApplyDisplay(PlayerPrefs.GetInt("DisplayResolutionIndex"), PlayerPrefs.GetInt("DisplayModeIndex", 0));
    }

    private static void ApplyDisplay(int resolutionIndex, int modeIndex)
    {
        Vector2Int resolution = modeIndex == 1
            ? new Vector2Int(1920, 1080)
            : Resolutions[Mathf.Clamp(resolutionIndex, 0, Resolutions.Length - 1)];
        Screen.SetResolution(resolution.x, resolution.y, modeIndex == 1 ? FullScreenMode.ExclusiveFullScreen : FullScreenMode.Windowed);
    }
    [SerializeField] private Slider sfxVolumeSlider;
    [SerializeField] private Slider masterVolumeSlider;
    [SerializeField] private Slider musicVolumeSlider;
    [SerializeField] private TMP_Text sfxValueText;
    [SerializeField] private TMP_Dropdown languageDropdown;

    public static float SfxVolume { get; private set; } = 0.8f;
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void RestoreMasterVolume()
        => AudioListener.volume = Mathf.Clamp01(PlayerPrefs.GetFloat("MasterVolume", 1f));
    public static int LanguageIndex { get; private set; }
    private bool initialized;
    private int resolutionIndex;
    private int modeIndex;

    private void Awake()
    {
        Initialize();
    }

    public void ToggleSettings()
    {
        if (settingsPopup == null) return;
        if (settingsPopup.activeSelf) CloseSettings();
        else OpenSettings();
    }

    private void Initialize()
    {
        if (initialized) return;
        initialized = true;
        SfxVolume = PlayerPrefs.GetFloat("SfxVolume", 0.8f);
        if (masterVolumeSlider != null) masterVolumeSlider.SetValueWithoutNotify(PlayerPrefs.GetFloat("MasterVolume", 1f));
        if (musicVolumeSlider != null) musicVolumeSlider.SetValueWithoutNotify(PlayerPrefs.GetFloat("MusicVolume", 1f));
        if (masterVolumeSlider != null) masterVolumeSlider.onValueChanged.AddListener(UpdateMasterVolume);
        if (musicVolumeSlider != null) musicVolumeSlider.onValueChanged.AddListener(UpdateMusicVolume);
        RefreshVolumeLabels();
        LanguageIndex = Mathf.Clamp(PlayerPrefs.GetInt("LanguageIndex", 0), 0, 2);

        LoadDisplayChoices();

        if (sfxVolumeSlider != null)
        {
            sfxVolumeSlider.value = SfxVolume;
            sfxVolumeSlider.onValueChanged.AddListener(UpdateSfxValueText);
            UpdateSfxValueText(SfxVolume);
        }

        if (languageDropdown != null)
        {
            languageDropdown.value = LanguageIndex;
            languageDropdown.RefreshShownValue();
        }


    }

    public void OpenSettings()
    {
        Initialize();
        LoadDisplayChoices();
        if (sfxVolumeSlider != null) sfxVolumeSlider.value = SfxVolume;
        if (masterVolumeSlider != null) masterVolumeSlider.SetValueWithoutNotify(PlayerPrefs.GetFloat("MasterVolume", 1f));
        if (musicVolumeSlider != null) musicVolumeSlider.SetValueWithoutNotify(PlayerPrefs.GetFloat("MusicVolume", 1f));
        RefreshVolumeLabels();
        if (languageDropdown != null) languageDropdown.SetValueWithoutNotify(LanguageIndex);
        if (settingsPopup != null) settingsPopup.transform.SetAsLastSibling();
        if (settingsPopup != null) settingsPopup.SetActive(true);
        SelectSettingsTab(0);
    }

    public void SelectSettingsTab(int tab)
    {
        if (languageDropdown != null) languageDropdown.Hide();
        if (soundPage != null) soundPage.SetActive(tab == 0);
        if (displayPage != null) displayPage.SetActive(tab == 1);
        if (languagePage != null) languagePage.SetActive(tab == 2);
    }

    public void CloseSettings()
    {
        if (settingsPopup != null) settingsPopup.SetActive(false);
    }

    private void LoadDisplayChoices()
    {
        resolutionIndex = Mathf.Clamp(PlayerPrefs.GetInt("DisplayResolutionIndex",
            Screen.width <= 960 ? 0 : Screen.width <= 1280 ? 1 : 2), 0, Resolutions.Length - 1);
        modeIndex = Mathf.Clamp(PlayerPrefs.GetInt("DisplayModeIndex", Screen.fullScreen ? 1 : 0), 0, 1);
        RefreshDisplayChoices();
    }

    public void StepScreenMode()
    {
        modeIndex = 1 - modeIndex;
        resolutionIndex = Resolutions.Length - 1;
        RefreshDisplayChoices();
    }

    public void PreviousResolution() => StepResolution(-1);
    public void NextResolution() => StepResolution(1);

    private void StepResolution(int direction)
    {
        if (modeIndex != 0) return;
        resolutionIndex = (resolutionIndex + direction + Resolutions.Length) % Resolutions.Length;
        RefreshDisplayChoices();
    }

    private void RefreshDisplayChoices()
    {
        if (modeIndex == 1) resolutionIndex = Resolutions.Length - 1;
        var resolution = Resolutions[resolutionIndex];
        if (resolutionValue != null) resolutionValue.text = $"{resolution.x} × {resolution.y}";
        if (screenModeValue != null) screenModeValue.text = modeIndex == 0 ? "창 모드" : "전체 화면";
        if (resolutionGroup == null) return;
        bool windowed = modeIndex == 0;
        resolutionGroup.alpha = windowed ? 1f : 0.4f;
        resolutionGroup.interactable = windowed;
        resolutionGroup.blocksRaycasts = windowed;
    }

    public void ApplySettings()
    {
        ApplyDisplay(resolutionIndex, modeIndex);

        SfxVolume = sfxVolumeSlider != null ? sfxVolumeSlider.value : SfxVolume;
        LanguageIndex = languageDropdown != null ? languageDropdown.value : LanguageIndex;

        PlayerPrefs.SetInt("ResolutionIndex", resolutionIndex);
        PlayerPrefs.SetInt("DisplayResolutionIndex", resolutionIndex);
        PlayerPrefs.SetInt("DisplayModeIndex", modeIndex);
        PlayerPrefs.SetFloat("SfxVolume", SfxVolume);
        float master = masterVolumeSlider != null ? masterVolumeSlider.value : PlayerPrefs.GetFloat("MasterVolume", 1f);
        PlayerPrefs.SetFloat("MasterVolume", Mathf.Clamp01(master));
        AudioListener.volume = Mathf.Clamp01(master);
        if (musicVolumeSlider != null) PlayerPrefs.SetFloat("MusicVolume", Mathf.Clamp01(musicVolumeSlider.value));
        PlayerPrefs.SetInt("LanguageIndex", LanguageIndex);
        PlayerPrefs.Save();

        CloseSettings();
    }

    private void UpdateSfxValueText(float value)
    {
        SfxVolume = Mathf.Clamp01(value);
        PlayerPrefs.SetFloat("SfxVolume", SfxVolume);
        if (sfxValueText != null)
        {
            sfxValueText.text = $"{Mathf.RoundToInt(value * 100f)}%";
        }
    }

    private void UpdateMasterVolume(float value)
    {
        AudioListener.volume = Mathf.Clamp01(value);
        PlayerPrefs.SetFloat("MasterVolume", AudioListener.volume);
        UpdateVolumeLabel(masterVolumeSlider, "MasterValueText", value);
    }

    private void UpdateMusicVolume(float value)
    {
        PlayerPrefs.SetFloat("MusicVolume", Mathf.Clamp01(value));
        UpdateVolumeLabel(musicVolumeSlider, "BackgroundValueText", value);
    }

    private void RefreshVolumeLabels()
    {
        if (masterVolumeSlider != null) UpdateVolumeLabel(masterVolumeSlider, "MasterValueText", masterVolumeSlider.value);
        if (musicVolumeSlider != null) UpdateVolumeLabel(musicVolumeSlider, "BackgroundValueText", musicVolumeSlider.value);
        if (sfxVolumeSlider != null && sfxValueText != null) sfxValueText.text = $"{Mathf.RoundToInt(sfxVolumeSlider.value * 100f)}%";
    }

    private static void UpdateVolumeLabel(Slider slider, string labelName, float value)
    {
        if (slider == null) return;
        foreach (var text in slider.transform.parent.GetComponentsInChildren<TMP_Text>(true))
            if (text.name == labelName) text.text = $"{Mathf.RoundToInt(Mathf.Clamp01(value) * 100f)}%";
    }
}
