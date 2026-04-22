using UnityEngine;
using UnityEngine.UI;
using TMPro;


/// HUD отображения полярности + информация об уровне (название, цель, таймер, подсказка).
/// Также содержит меню паузы.

public class PolarityHUD : MonoBehaviour
{
    [Header("Polarity UI")]
    public Image polarityIcon;
    public TextMeshProUGUI polarityLabel;
    public Image vignetteImage;

    [Header("Level Info")]
    public TextMeshProUGUI levelTitle;
    public TextMeshProUGUI objectiveText;
    public TextMeshProUGUI timerText;
    public TextMeshProUGUI hintText;

    [Header("Colors")]
    public Color positiveColor = new Color(1f, 0.25f, 0.25f, 0.08f);
    public Color negativeColor = new Color(0.25f, 0.45f, 1f, 0.08f);
    public Color positiveIconColor = new Color(1f, 0.35f, 0.35f);
    public Color negativeIconColor = new Color(0.35f, 0.55f, 1f);

    [Header("Sprites")]
    public Sprite positiveSprite;
    public Sprite negativeSprite;

    [Header("Pause Menu")]
    public GameObject pauseMenuPanel;
    public Button resumeButton;
    public Button restartButton;
    public Button quitButton;

    private PlayerPolarityController _polarityCtrl;
    private FirstPersonController _fps;
    private bool _paused;

    void Start()
    {
        _polarityCtrl = FindFirstObjectByType<PlayerPolarityController>();
        _fps = FindFirstObjectByType<FirstPersonController>();

        if (_polarityCtrl != null)
        {
            _polarityCtrl.OnPolarityChanged.AddListener(OnPolarityChanged);
            OnPolarityChanged(_polarityCtrl.CurrentPolarity);
        }

        if (resumeButton) resumeButton.onClick.AddListener(ResumeGame);
        if (restartButton) restartButton.onClick.AddListener(RestartLevel);
        if (quitButton) quitButton.onClick.AddListener(QuitToMenu);

        ShowPauseMenu(false);
    }

    void Update()
    {
        if (timerText == null) return;
        if (!_paused)
        {
            GameManager.CurrentLevelTime += Time.deltaTime;
        }
        timerText.text = FormatTime(GameManager.CurrentLevelTime);
    }

    void OnDestroy()
    {
        if (_polarityCtrl != null)
            _polarityCtrl.OnPolarityChanged.RemoveListener(OnPolarityChanged);
    }

    public void SetLevelInfo(string title, string objective)
    {
        if (levelTitle != null) levelTitle.text = title;
        if (objectiveText != null) objectiveText.text = objective;
    }

    public void SetHint(string hint)
    {
        if (hintText != null) hintText.text = hint;
    }

    void OnPolarityChanged(Polarity p)
    {
        bool isPos = p == Polarity.Positive;

        if (polarityIcon != null)
        {
            polarityIcon.color = isPos ? positiveIconColor : negativeIconColor;
            if (isPos && positiveSprite != null) polarityIcon.sprite = positiveSprite;
            if (!isPos && negativeSprite != null) polarityIcon.sprite = negativeSprite;
        }

        if (polarityLabel != null)
        {
            polarityLabel.text = isPos ? "+  ПЛЮС" : "−  МИНУС";
            polarityLabel.color = isPos ? positiveIconColor : negativeIconColor;
        }

        if (vignetteImage != null)
        {
            vignetteImage.color = isPos ? positiveColor : negativeColor;
        }
    }

    public void ShowPauseMenu(bool show)
    {
        _paused = show;
        if (pauseMenuPanel != null)
            pauseMenuPanel.SetActive(show);
    }

    void ResumeGame()
    {
        if (_fps != null) _fps.SetPaused(false);
        else
        {
            Time.timeScale = 1f;
            ShowPauseMenu(false);
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
    }

    void RestartLevel()
    {
        GameManager.RestartCurrentLevel();
    }

    void QuitToMenu()
    {
        GameManager.LoadMainMenu();
    }

    static string FormatTime(float t)
    {
        int m = Mathf.FloorToInt(t / 60f);
        int s = Mathf.FloorToInt(t % 60f);
        int ms = Mathf.FloorToInt((t - Mathf.Floor(t)) * 100f);
        return $"{m:00}:{s:00}.{ms:00}";
    }
}
