using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Статический менеджер прогресса и навигации между сценами.
/// Build index: 0=MainMenu, 1=Level01, 2=Level02, 3=Level03.
/// </summary>
public static class GameManager
{
    public const int MainMenuIndex = 0;
    public const int FirstLevelIndex = 1;
    public const int TotalLevels = 3;
    public const int LastLevelIndex = FirstLevelIndex + TotalLevels - 1;

    private const string KEY_UNLOCKED = "magshift_unlocked";
    private const string KEY_BEST_TIME_PREFIX = "magshift_besttime_";

    public static int CurrentLevel { get; private set; } = 0;
    public static float CurrentLevelTime { get; set; } = 0f;

    public static int UnlockedLevels
    {
        get => Mathf.Max(1, PlayerPrefs.GetInt(KEY_UNLOCKED, 1));
        set
        {
            PlayerPrefs.SetInt(KEY_UNLOCKED, Mathf.Clamp(value, 1, TotalLevels));
            PlayerPrefs.Save();
        }
    }

    public static float GetBestTime(int levelNumber)
        => PlayerPrefs.GetFloat(KEY_BEST_TIME_PREFIX + levelNumber, -1f);

    public static void SetBestTime(int levelNumber, float time)
    {
        float prev = GetBestTime(levelNumber);
        if (prev < 0f || time < prev)
        {
            PlayerPrefs.SetFloat(KEY_BEST_TIME_PREFIX + levelNumber, time);
            PlayerPrefs.Save();
        }
    }

    public static void LoadMainMenu()
    {
        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        SceneManager.LoadScene(MainMenuIndex);
    }

    public static void LoadLevel(int levelNumber)
    {
        int buildIdx = FirstLevelIndex + (levelNumber - 1);
        if (buildIdx < FirstLevelIndex || buildIdx > LastLevelIndex) return;
        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        CurrentLevel = levelNumber;
        CurrentLevelTime = 0f;
        SceneManager.LoadScene(buildIdx);
    }

    public static void RestartCurrentLevel()
    {
        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        CurrentLevelTime = 0f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public static void CompleteLevel()
    {
        int completed = CurrentLevel;
        if (completed > 0)
        {
            SetBestTime(completed, CurrentLevelTime);
            if (completed < TotalLevels)
                UnlockedLevels = Mathf.Max(UnlockedLevels, completed + 1);
        }

        int nextBuild = SceneManager.GetActiveScene().buildIndex + 1;
        if (nextBuild > LastLevelIndex)
            LoadMainMenu();
        else
        {
            CurrentLevel = completed + 1;
            CurrentLevelTime = 0f;
            SceneManager.LoadScene(nextBuild);
        }
    }

    /// <summary>Сбросить прогресс (для кнопки "Reset" в меню).</summary>
    public static void ResetProgress()
    {
        PlayerPrefs.DeleteKey(KEY_UNLOCKED);
        for (int i = 1; i <= TotalLevels; i++)
            PlayerPrefs.DeleteKey(KEY_BEST_TIME_PREFIX + i);
        PlayerPrefs.Save();
    }
}
