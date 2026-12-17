using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    static readonly Vector2 C = new Vector2(0.5f, 0.5f);

    [Header("Rules")]
    public float timeLimit = 240f;
    [Tooltip("Seconds at the start of the level during which the ghosts stay still.")]
    public float graceTime = 6f;
    [Tooltip("Scene loaded by the NEXT LEVEL button after winning. Leave empty on the last level.")]
    public string nextLevelScene = "";

    [Header("References")]
    public ExitGate gate;

    public bool IsPlaying { get { return !ended && !paused; } }
    public bool GraceOver { get { return timeLimit - TimeLeft >= graceTime; } }
    public int KeysCollected { get; private set; }
    public int TotalKeys { get; private set; }
    public float TimeLeft { get; private set; }

    TextMeshProUGUI keyText, timerText, messageText, endTitle, endInfo;
    GameObject endPanel, pausePanel;
    Button nextButton, restartButton, endMenuButton;
    AudioSource sfxSource, ambientSource;
    bool ended, paused;
    float messageTimer;

    void Awake()
    {
        Instance = this;
        Time.timeScale = 1f;
        GameSettings.Apply();

        sfxSource = gameObject.AddComponent<AudioSource>();
        sfxSource.playOnAwake = false;
        sfxSource.spatialBlend = 0f;

        ambientSource = gameObject.AddComponent<AudioSource>();
        ambientSource.clip = Sfx.Ambient;
        ambientSource.loop = true;
        ambientSource.spatialBlend = 0f;
        ambientSource.volume = 0.4f * GameSettings.Music;

        UiFactory.EnsureEventSystem();
        BuildUi();
    }

    void Start()
    {
        if (gate == null) gate = FindAnyObjectByType<ExitGate>();
        TotalKeys = FindObjectsByType<Collectible>().Length;
        KeysCollected = 0;
        TimeLeft = timeLimit;
        ended = false;
        paused = false;

        ambientSource.Play();
        LockCursor(true);
        UpdateKeyText();
        UpdateTimerText();
        ShowMessage(Loc.F("intro", TotalKeys), 9f);
    }

    void BuildUi()
    {
        Vector2 topLeft = new Vector2(0f, 1f), topRight = new Vector2(1f, 1f), topCenter = new Vector2(0.5f, 1f);
        Transform ui = UiFactory.CreateCanvas("HUD");

        keyText = UiFactory.CreateText(ui, "KeyText", "", 44f, TextAlignmentOptions.TopLeft, topLeft, topLeft, new Vector2(40f, -30f), new Vector2(600f, 60f));
        keyText.color = new Color(1f, 0.85f, 0.2f);
        timerText = UiFactory.CreateText(ui, "TimerText", "", 44f, TextAlignmentOptions.TopRight, topRight, topRight, new Vector2(-40f, -30f), new Vector2(300f, 60f));
        messageText = UiFactory.CreateText(ui, "MessageText", "", 34f, TextAlignmentOptions.Top, topCenter, topCenter, new Vector2(0f, -110f), new Vector2(1500f, 140f));
        UiFactory.CreateCrosshair(ui);

        // End panel
        endPanel = UiFactory.CreatePanel(ui, "EndPanel", new Color(0f, 0f, 0f, 0.8f));
        endTitle = UiFactory.CreateText(endPanel.transform, "EndTitle", "", 96f, TextAlignmentOptions.Center, C, C, new Vector2(0f, 150f), new Vector2(1500f, 140f));
        endInfo = UiFactory.CreateText(endPanel.transform, "EndInfo", "", 40f, TextAlignmentOptions.Center, C, C, new Vector2(0f, -20f), new Vector2(1300f, 240f), false);
        nextButton = UiFactory.CreateButton(endPanel.transform, "NextButton", "next", null, new Vector2(0f, -200f), new Vector2(520f, 80f), NextLevel);
        restartButton = UiFactory.CreateButton(endPanel.transform, "RestartButton", "restart", null, new Vector2(0f, -300f), new Vector2(520f, 80f), Restart);
        endMenuButton = UiFactory.CreateButton(endPanel.transform, "MenuButton", "menu", null, new Vector2(0f, -400f), new Vector2(520f, 80f), GoToMenu);
        endPanel.SetActive(false);

        // Pause panel
        pausePanel = UiFactory.CreatePanel(ui, "PausePanel", new Color(0f, 0f, 0f, 0.75f));
        UiFactory.CreateLabel(pausePanel.transform, "PauseTitle", "paused", 96f, TextAlignmentOptions.Center, C, C, new Vector2(0f, 200f), new Vector2(1500f, 140f));
        UiFactory.CreateButton(pausePanel.transform, "ResumeButton", "resume", null, new Vector2(0f, 40f), new Vector2(520f, 80f), () => SetPaused(false));
        UiFactory.CreateButton(pausePanel.transform, "PauseRestartButton", "restart", null, new Vector2(0f, -60f), new Vector2(520f, 80f), Restart);
        UiFactory.CreateButton(pausePanel.transform, "PauseMenuButton", "menu", null, new Vector2(0f, -160f), new Vector2(520f, 80f), GoToMenu);
        pausePanel.SetActive(false);
    }

    void Update()
    {
        Keyboard kb = Keyboard.current;

        if (messageTimer > 0f)
        {
            messageTimer -= Time.unscaledDeltaTime;
            if (messageTimer <= 0f && messageText != null) messageText.text = string.Empty;
        }

        if (!ended)
        {
            if (kb != null && kb.escapeKey.wasPressedThisFrame) SetPaused(!paused);
            if (paused) return;

            TimeLeft -= Time.deltaTime;
            if (TimeLeft <= 0f)
            {
                TimeLeft = 0f;
                UpdateTimerText();
                Play(Sfx.Caught);
                EndGame(false, "time_title", Loc.F("time_info", KeysCollected, TotalKeys));
                return;
            }
            UpdateTimerText();

            // Click the game view to grab the mouse again (e.g. after pressing Esc in the editor)
            if (Cursor.lockState != CursorLockMode.Locked && Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
                LockCursor(true);
        }
        else if (kb != null && kb.rKey.wasPressedThisFrame)
        {
            Restart();
        }
    }

    public void CollectKey()
    {
        if (!IsPlaying) return;
        KeysCollected++;
        UpdateKeyText();
        Play(Sfx.Pickup);

        if (KeysCollected >= TotalKeys)
        {
            if (gate != null) gate.Unlock();
            Play(Sfx.GateOpen);
            ShowMessage(Loc.T("all_keys"), 6f);
        }
        else
        {
            ShowMessage(Loc.F("key_found", KeysCollected, TotalKeys), 2.5f);
        }
    }

    public void PlayerCaught()
    {
        if (!IsPlaying) return;
        Play(Sfx.Caught);
        EndGame(false, "go_title", Loc.F("go_caught", KeysCollected, TotalKeys));
    }

    public void PlayerEscaped()
    {
        if (!IsPlaying) return;
        if (gate != null && !gate.IsOpen) return;
        Play(Sfx.Win);
        EndGame(true, "win_title", Loc.F("win_info", FormatTime(TimeLeft)));
    }

    public void ShowMessage(string text, float seconds)
    {
        if (messageText == null) return;
        messageText.text = text;
        messageTimer = seconds;
    }

    public void Restart()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void NextLevel()
    {
        Time.timeScale = 1f;
        if (!string.IsNullOrEmpty(nextLevelScene)) SceneManager.LoadScene(nextLevelScene);
    }

    public void GoToMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }

    void SetPaused(bool value)
    {
        paused = value;
        Time.timeScale = value ? 0f : 1f;
        pausePanel.SetActive(value);
        LockCursor(!value);
    }

    void EndGame(bool win, string titleKey, string info)
    {
        ended = true;
        paused = false;
        Time.timeScale = 1f;
        pausePanel.SetActive(false);
        LockCursor(false);

        bool hasNext = win && !string.IsNullOrEmpty(nextLevelScene) && Application.CanStreamedLevelBeLoaded(nextLevelScene);
        if (win && !hasNext) info += "\n" + Loc.T("beat_game");

        endPanel.SetActive(true);
        endTitle.text = Loc.T(titleKey);
        endTitle.color = win ? new Color(0.3f, 1f, 0.4f) : new Color(1f, 0.25f, 0.25f);
        endInfo.text = info + "\n\n" + Loc.T("end_hint");
        messageText.text = string.Empty;

        float y = -200f;
        nextButton.gameObject.SetActive(hasNext);
        if (hasNext)
        {
            ((RectTransform)nextButton.transform).anchoredPosition = new Vector2(0f, y);
            y -= 100f;
        }
        ((RectTransform)restartButton.transform).anchoredPosition = new Vector2(0f, y);
        y -= 100f;
        ((RectTransform)endMenuButton.transform).anchoredPosition = new Vector2(0f, y);
    }

    void UpdateKeyText()
    {
        keyText.text = Loc.T("hud_keys") + "  " + KeysCollected + "/" + TotalKeys;
    }

    void UpdateTimerText()
    {
        timerText.text = FormatTime(TimeLeft);
        timerText.color = TimeLeft <= 30f ? new Color(1f, 0.3f, 0.3f) : Color.white;
    }

    void Play(AudioClip clip)
    {
        if (clip != null) sfxSource.PlayOneShot(clip, 0.8f * GameSettings.Sfx);
    }

    static void LockCursor(bool locked)
    {
        Cursor.lockState = locked ? CursorLockMode.Locked : CursorLockMode.None;
        Cursor.visible = !locked;
    }

    static string FormatTime(float seconds)
    {
        int total = Mathf.CeilToInt(seconds);
        return (total / 60).ToString("00") + ":" + (total % 60).ToString("00");
    }
}
