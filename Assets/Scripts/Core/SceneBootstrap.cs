using UnityEngine;
using UnityEngine.SceneManagement;


/// Рантайм-хук: после загрузки каждой сцены создаёт пустой GameObject
/// и добавляет на него нужный *Builder по buildIndex.
/// 
/// Благодаря этому в .unity файлах вообще нет ссылок на скрипты — сцены остаются
/// минимальными и не зависят от GUID'ов, которые Unity генерирует при импорте.
///
/// Build index соглашение:
///   0 = MainMenu
///   1 = Level01
///   2 = Level02
///   3 = Level03

public static class SceneBootstrap
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void Install()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        // Уже есть билдер в сцене (случай ручного тестирования)?
        if (Object.FindFirstObjectByType<LevelBuilderBase>() != null) return;
        if (Object.FindFirstObjectByType<MainMenuBuilder>() != null) return;

        int idx = scene.buildIndex;
        // Если сцена не в build settings (idx == -1), матчим по имени
        string n = scene.name.ToLowerInvariant();

        GameObject go = new GameObject("[Bootstrap]");
        if (idx == 0 || n.Contains("menu"))
            go.AddComponent<MainMenuBuilder>();
        else if (idx == 1 || n.Contains("level01") || n.Contains("level1"))
            go.AddComponent<Level01Builder>();
        else if (idx == 2 || n.Contains("level02") || n.Contains("level2"))
            go.AddComponent<Level02Builder>();
        else if (idx == 3 || n.Contains("level03") || n.Contains("level3"))
            go.AddComponent<Level03Builder>();
        else
        {
            // Фолбэк — главное меню
            go.AddComponent<MainMenuBuilder>();
        }
    }
}
