using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenu : MonoBehaviour
{
    static readonly Vector2 C = new Vector2(0.5f, 0.5f);
    static readonly Color Gold = new Color(1f, 0.82f, 0.25f);
    static readonly Color Grey = new Color(0.7f, 0.72f, 0.8f);
    static readonly Color Dark = new Color(0.2f, 0.22f, 0.3f);

    GameObject mainPanel, settingsPanel;
    AudioSource music, preview;
    Button enButton, viButton;
    TextMeshProUGUI masterValue, musicValue, sfxValue;
    float lastPreview;

    void Start()
    {
        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        GameSettings.Apply();
        UiFactory.EnsureEventSystem();

        music = gameObject.AddComponent<AudioSource>();
        music.clip = Sfx.Ambient;
        music.loop = true;
        music.spatialBlend = 0f;
        music.volume = 0.4f * GameSettings.Music;
        music.Play();
        preview = gameObject.AddComponent<AudioSource>();
        preview.spatialBlend = 0f;

        Transform ui = UiFactory.CreateCanvas("MenuUI");
        BuildMainPanel(ui);
        BuildSettingsPanel(ui);
        ShowMain();
    }

    void BuildMainPanel(Transform ui)
    {
        mainPanel = UiFactory.CreateGroup(ui, "MainPanel");
        Transform p = mainPanel.transform;

        TextMeshProUGUI title = UiFactory.CreateLabel(p, "Title", "title", 110f, TextAlignmentOptions.Center, C, C, new Vector2(0f, 330f), new Vector2(1700f, 150f));
        title.color = Gold;
        TextMeshProUGUI sub = UiFactory.CreateLabel(p, "Subtitle", "subtitle", 38f, TextAlignmentOptions.Center, C, C, new Vector2(0f, 235f), new Vector2(1400f, 60f), false);
        sub.color = Grey;

        UiFactory.CreateButton(p, "Level1Button", "level1", null, new Vector2(0f, 110f), new Vector2(900f, 90f), () => LoadLevel("Level1"));
        TextMeshProUGUI d1 = UiFactory.CreateLabel(p, "Level1Desc", "level1_desc", 28f, TextAlignmentOptions.Center, C, C, new Vector2(0f, 48f), new Vector2(900f, 40f), false);
        d1.color = Grey;

        UiFactory.CreateButton(p, "Level2Button", "level2", null, new Vector2(0f, -40f), new Vector2(900f, 90f), () => LoadLevel("Level2"));
        TextMeshProUGUI d2 = UiFactory.CreateLabel(p, "Level2Desc", "level2_desc", 28f, TextAlignmentOptions.Center, C, C, new Vector2(0f, -102f), new Vector2(900f, 40f), false);
        d2.color = new Color(1f, 0.5f, 0.45f);

        UiFactory.CreateButton(p, "SettingsButton", "settings", null, new Vector2(0f, -215f), new Vector2(520f, 80f), ShowSettings);
        UiFactory.CreateButton(p, "QuitButton", "quit", null, new Vector2(0f, -315f), new Vector2(520f, 80f), Quit);

        TextMeshProUGUI controls = UiFactory.CreateLabel(p, "Controls", "controls", 28f, TextAlignmentOptions.Center, C, C, new Vector2(0f, -440f), new Vector2(1800f, 50f), false);
        controls.color = Grey;
    }

    void BuildSettingsPanel(Transform ui)
    {
        settingsPanel = UiFactory.CreateGroup(ui, "SettingsPanel");
        Transform p = settingsPanel.transform;

        TextMeshProUGUI title = UiFactory.CreateLabel(p, "SettingsTitle", "settings", 90f, TextAlignmentOptions.Center, C, C, new Vector2(0f, 340f), new Vector2(1400f, 130f));
        title.color = Gold;

        masterValue = VolumeRow(p, "vol_master", 170f, GameSettings.Master, v => { GameSettings.Master = v; });
        musicValue = VolumeRow(p, "vol_music", 70f, GameSettings.Music, v => { GameSettings.Music = v; music.volume = 0.4f * v; });
        sfxValue = VolumeRow(p, "vol_sfx", -30f, GameSettings.Sfx, v =>
        {
            GameSettings.Sfx = v;
            if (Time.unscaledTime - lastPreview > 0.2f)
            {
                lastPreview = Time.unscaledTime;
                preview.PlayOneShot(Sfx.Pickup, v);
            }
        });

        TextMeshProUGUI langLabel = UiFactory.CreateLabel(p, "LanguageLabel", "language", 40f, TextAlignmentOptions.MidlineRight, C, C, new Vector2(-420f, -150f), new Vector2(560f, 60f), false);
        enButton = UiFactory.CreateButton(p, "EnglishButton", null, "English", new Vector2(40f, -150f), new Vector2(270f, 80f), () => Loc.Set(Loc.Lang.English));
        viButton = UiFactory.CreateButton(p, "VietnameseButton", null, "Tiếng Việt", new Vector2(330f, -150f), new Vector2(270f, 80f), () => Loc.Set(Loc.Lang.Vietnamese));
        Loc.Changed += RefreshLanguageButtons;
        RefreshLanguageButtons();

        UiFactory.CreateButton(p, "BackButton", "back", null, new Vector2(0f, -300f), new Vector2(520f, 80f), ShowMain);
    }

    TextMeshProUGUI VolumeRow(Transform parent, string key, float y, float value, UnityEngine.Events.UnityAction<float> onChanged)
    {
        UiFactory.CreateLabel(parent, key + "_Label", key, 40f, TextAlignmentOptions.MidlineRight, C, C, new Vector2(-420f, y), new Vector2(560f, 60f), false);
        TextMeshProUGUI valueText = UiFactory.CreateText(parent, key + "_Value", Percent(value), 36f, TextAlignmentOptions.MidlineLeft, C, C, new Vector2(520f, y), new Vector2(140f, 60f), false);
        UiFactory.CreateSlider(parent, key + "_Slider", new Vector2(160f, y), new Vector2(560f, 40f), value, v =>
        {
            valueText.text = Percent(v);
            onChanged(v);
        });
        return valueText;
    }

    static string Percent(float v)
    {
        return Mathf.RoundToInt(v * 100f) + "%";
    }

    void RefreshLanguageButtons()
    {
        if (enButton == null || viButton == null) return;
        Color on = new Color(0.85f, 0.62f, 0.12f, 1f);
        UiFactory.SetButtonColor(enButton, Loc.Current == Loc.Lang.English ? on : Dark);
        UiFactory.SetButtonColor(viButton, Loc.Current == Loc.Lang.Vietnamese ? on : Dark);
    }

    void OnDestroy()
    {
        Loc.Changed -= RefreshLanguageButtons;
    }

    void ShowMain()
    {
        mainPanel.SetActive(true);
        settingsPanel.SetActive(false);
    }

    void ShowSettings()
    {
        mainPanel.SetActive(false);
        settingsPanel.SetActive(true);
    }

    void LoadLevel(string sceneName)
    {
        SceneManager.LoadScene(sceneName);
    }

    void Quit()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
