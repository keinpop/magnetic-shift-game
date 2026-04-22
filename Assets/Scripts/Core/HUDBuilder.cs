using UnityEngine;
using UnityEngine.UI;
using TMPro;


/// Процедурно строит Canvas с полным игровым HUD
/// (полярность, виньетка, заголовок уровня, таймер, подсказка, меню паузы).

public static class HUDBuilder
{
    public static PolarityHUD BuildGameHUD(string levelTitle, string objective, string hint)
    {
        // Canvas
        var canvasGo = new GameObject("GameHUD");
        var canvas = canvasGo.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 10;
        canvasGo.AddComponent<CanvasScaler>().uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        canvasGo.GetComponent<CanvasScaler>().referenceResolution = new Vector2(1920, 1080);
        canvasGo.AddComponent<GraphicRaycaster>();

        // EventSystem (для кнопок паузы)
        EnsureEventSystem();

        // Виньетка
        var vignette = CreateImage(canvasGo.transform, "Vignette", Color.clear, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
        // её спрайт — дефолтный прозрачный прямоугольник (Image.color используется)

        // Иконка полярности (левый верх)
        var iconGo = CreateImage(canvasGo.transform, "PolarityIcon", Color.white,
            new Vector2(0f, 1f), new Vector2(0f, 1f),
            new Vector2(56f, -56f), new Vector2(96f, 96f));
        var iconImg = iconGo.GetComponent<Image>();
        iconImg.sprite = GenerateCircleSprite();

        // Лейбл полярности (справа от иконки)
        var polarityLabel = CreateTMP(canvasGo.transform, "PolarityLabel", "−  МИНУС",
            new Vector2(0f, 1f), new Vector2(0f, 1f),
            new Vector2(290f, -104f), new Vector2(440f, 56f),
            38, TextAlignmentOptions.Left);
        polarityLabel.fontStyle = FontStyles.Bold;

        // Заголовок уровня (центр-верх)
        var levelTitleTmp = CreateTMP(canvasGo.transform, "LevelTitle", levelTitle,
            new Vector2(0.5f, 1f), new Vector2(0.5f, 1f),
            new Vector2(0f, -48f), new Vector2(900f, 60f),
            42, TextAlignmentOptions.Center);
        levelTitleTmp.color = new Color(1f, 1f, 1f, 0.95f);
        levelTitleTmp.fontStyle = FontStyles.Bold;

        // Цель уровня (под заголовком)
        var objectiveTmp = CreateTMP(canvasGo.transform, "Objective", objective,
            new Vector2(0.5f, 1f), new Vector2(0.5f, 1f),
            new Vector2(0f, -100f), new Vector2(1200f, 40f),
            26, TextAlignmentOptions.Center);
        objectiveTmp.color = new Color(0.85f, 0.95f, 1f, 0.8f);

        // Таймер (правый верх)
        var timerTmp = CreateTMP(canvasGo.transform, "Timer", "00:00",
            new Vector2(1f, 1f), new Vector2(1f, 1f),
            new Vector2(-130f, -40f), new Vector2(220f, 50f),
            40, TextAlignmentOptions.Right);
        timerTmp.fontStyle = FontStyles.Bold;

        // Подсказка уровня (над футером с управлением)
        var hintTmp = CreateTMP(canvasGo.transform, "Hint", hint,
            new Vector2(0.5f, 0f), new Vector2(0.5f, 0f),
            new Vector2(0f, 90f), new Vector2(1600f, 50f),
            24, TextAlignmentOptions.Center);
        hintTmp.color = new Color(1f, 0.95f, 0.7f);

        // Футер с управлением (всегда виден, независимо от уровня)
        var controlsTmp = CreateTMP(canvasGo.transform, "ControlsFooter",
            "[Q] сменить полярность   •   [WASD] движение   •   [SPACE] прыжок   •   [H] подсказки   •   [ESC] пауза",
            new Vector2(0.5f, 0f), new Vector2(0.5f, 0f),
            new Vector2(0f, 35f), new Vector2(1600f, 40f),
            22, TextAlignmentOptions.Center);
        controlsTmp.color = new Color(1f, 1f, 1f, 0.55f);

        // Прицел (центр)
        var crosshair = CreateImage(canvasGo.transform, "Crosshair", new Color(1f, 1f, 1f, 0.65f),
            new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
            Vector2.zero, new Vector2(6f, 6f));
        crosshair.GetComponent<Image>().sprite = GenerateCircleSprite();

        // Меню паузы
        var pauseRoot = new GameObject("PauseMenu");
        pauseRoot.transform.SetParent(canvasGo.transform, false);
        var pauseRT = pauseRoot.AddComponent<RectTransform>();
        pauseRT.anchorMin = Vector2.zero;
        pauseRT.anchorMax = Vector2.one;
        pauseRT.offsetMin = Vector2.zero;
        pauseRT.offsetMax = Vector2.zero;
        var pauseBg = pauseRoot.AddComponent<Image>();
        pauseBg.color = new Color(0f, 0f, 0f, 0.7f);

        CreateTMP(pauseRoot.transform, "PauseTitle", "ПАУЗА",
            new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
            new Vector2(0f, 180f), new Vector2(400f, 80f),
            64, TextAlignmentOptions.Center).fontStyle = FontStyles.Bold;

        var resumeBtn = CreateButton(pauseRoot.transform, "ResumeBtn", "ПРОДОЛЖИТЬ",
            new Vector2(0f, 60f), new Vector2(360f, 60f));
        var restartBtn = CreateButton(pauseRoot.transform, "RestartBtn", "ПЕРЕЗАПУСК",
            new Vector2(0f, -10f), new Vector2(360f, 60f));
        var menuBtn = CreateButton(pauseRoot.transform, "MenuBtn", "ГЛАВНОЕ МЕНЮ",
            new Vector2(0f, -80f), new Vector2(360f, 60f));

        // PolarityHUD-компонент на canvasGo
        var hud = canvasGo.AddComponent<PolarityHUD>();
        hud.polarityIcon = iconImg;
        hud.polarityLabel = polarityLabel;
        hud.vignetteImage = vignette.GetComponent<Image>();
        hud.positiveSprite = iconImg.sprite;
        hud.negativeSprite = iconImg.sprite;
        hud.levelTitle = levelTitleTmp;
        hud.objectiveText = objectiveTmp;
        hud.timerText = timerTmp;
        hud.hintText = hintTmp;
        hud.pauseMenuPanel = pauseRoot;
        hud.resumeButton = resumeBtn;
        hud.restartButton = restartBtn;
        hud.quitButton = menuBtn;

        hud.SetLevelInfo(levelTitle, objective);

        return hud;
    }

    public static Canvas BuildMenuCanvas(out Transform root)
    {
        var canvasGo = new GameObject("MenuCanvas");
        var canvas = canvasGo.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 0;
        canvasGo.AddComponent<CanvasScaler>().uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        canvasGo.GetComponent<CanvasScaler>().referenceResolution = new Vector2(1920, 1080);
        canvasGo.AddComponent<GraphicRaycaster>();
        EnsureEventSystem();
        root = canvasGo.transform;
        return canvas;
    }

    // Хелперы─────────────────────────────────────────────────
    static void EnsureEventSystem()
    {
        if (Object.FindFirstObjectByType<UnityEngine.EventSystems.EventSystem>() != null) return;
        var es = new GameObject("EventSystem");
        es.AddComponent<UnityEngine.EventSystems.EventSystem>();
        es.AddComponent<UnityEngine.EventSystems.StandaloneInputModule>();
    }

    static GameObject CreateImage(Transform parent, string name, Color color,
        Vector2 anchorMin, Vector2 anchorMax, Vector2 anchoredPos, Vector2 size)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent, false);
        var rt = go.AddComponent<RectTransform>();
        rt.anchorMin = anchorMin;
        rt.anchorMax = anchorMax;
        if (anchorMin == Vector2.zero && anchorMax == Vector2.one)
        {
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
        }
        else
        {
            rt.sizeDelta = size;
            rt.anchoredPosition = anchoredPos;
        }
        var img = go.AddComponent<Image>();
        img.color = color;
        img.raycastTarget = false;
        return go;
    }

    public static TextMeshProUGUI CreateTMP(Transform parent, string name, string text,
        Vector2 anchorMin, Vector2 anchorMax, Vector2 anchoredPos, Vector2 size,
        float fontSize, TextAlignmentOptions alignment)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent, false);
        var rt = go.AddComponent<RectTransform>();
        rt.anchorMin = anchorMin;
        rt.anchorMax = anchorMax;
        rt.sizeDelta = size;
        rt.anchoredPosition = anchoredPos;
        var tmp = go.AddComponent<TextMeshProUGUI>();
        tmp.text = text;
        tmp.fontSize = fontSize;
        tmp.alignment = alignment;
        tmp.color = Color.white;
        tmp.raycastTarget = false;
        return tmp;
    }

    public static Button CreateButton(Transform parent, string name, string label,
        Vector2 anchoredPos, Vector2 size)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent, false);
        var rt = go.AddComponent<RectTransform>();
        rt.anchorMin = new Vector2(0.5f, 0.5f);
        rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.sizeDelta = size;
        rt.anchoredPosition = anchoredPos;
        var img = go.AddComponent<Image>();
        img.color = new Color(0.15f, 0.18f, 0.25f, 0.95f);
        var btn = go.AddComponent<Button>();
        var colors = btn.colors;
        colors.normalColor = new Color(0.2f, 0.25f, 0.35f, 1f);
        colors.highlightedColor = new Color(0.35f, 0.55f, 0.9f, 1f);
        colors.pressedColor = new Color(0.1f, 0.2f, 0.45f, 1f);
        colors.selectedColor = colors.highlightedColor;
        btn.colors = colors;

        var labelGo = new GameObject("Label");
        labelGo.transform.SetParent(go.transform, false);
        var labelRt = labelGo.AddComponent<RectTransform>();
        labelRt.anchorMin = Vector2.zero;
        labelRt.anchorMax = Vector2.one;
        labelRt.offsetMin = Vector2.zero;
        labelRt.offsetMax = Vector2.zero;
        var tmp = labelGo.AddComponent<TextMeshProUGUI>();
        tmp.text = label;
        tmp.fontSize = 28;
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.color = Color.white;
        tmp.raycastTarget = false;
        tmp.fontStyle = FontStyles.Bold;

        return btn;
    }

    // Генерация спрайта-кружка процедурно
    static Sprite _circle;
    public static Sprite GenerateCircleSprite()
    {
        if (_circle != null) return _circle;
        int size = 128;
        var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        tex.wrapMode = TextureWrapMode.Clamp;
        float r = size * 0.5f;
        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float dx = x - r + 0.5f;
                float dy = y - r + 0.5f;
                float d = Mathf.Sqrt(dx * dx + dy * dy);
                float a = Mathf.Clamp01(1f - (d - (r - 1f)));
                if (d > r) a = 0f;
                tex.SetPixel(x, y, new Color(1f, 1f, 1f, a));
            }
        }
        tex.Apply();
        _circle = Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f));
        return _circle;
    }
}
