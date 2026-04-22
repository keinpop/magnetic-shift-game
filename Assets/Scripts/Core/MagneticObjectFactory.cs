using UnityEngine;


/// Фабрика игровых объектов для процедурной сборки уровней.
/// Все методы создают готовый GameObject со всеми нужными компонентами,
/// материалами и настройками.

public static class MagneticObjectFactory
{
    // Общие цвета
    public static readonly Color ColorPositive = new Color(0.95f, 0.25f, 0.25f);
    public static readonly Color ColorNegative = new Color(0.25f, 0.45f, 1f);
    public static readonly Color ColorNeutral = new Color(0.55f, 0.55f, 0.58f);
    public static readonly Color ColorMovable = new Color(0.85f, 0.75f, 0.25f);
    public static readonly Color ColorPlate = new Color(0.35f, 0.8f, 0.35f);
    public static readonly Color ColorDoor = new Color(0.3f, 0.25f, 0.2f);
    public static readonly Color ColorExit = new Color(0.3f, 1f, 0.5f);
    public static readonly Color ColorHazard = new Color(1f, 0.1f, 0.1f);

    private static Shader _standardShader;
    private static Shader StandardShader
    {
        get
        {
            if (_standardShader == null)
                _standardShader = Shader.Find("Standard") ?? Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Unlit/Color");
            return _standardShader;
        }
    }

    public static Material MakeMaterial(Color c, bool emissive = false)
    {
        var m = new Material(StandardShader);
        m.color = c;
        if (m.HasProperty("_BaseColor")) m.SetColor("_BaseColor", c);
        if (emissive)
        {
            if (m.HasProperty("_EmissionColor"))
            {
                m.EnableKeyword("_EMISSION");
                m.SetColor("_EmissionColor", c * 0.8f);
            }
        }
        return m;
    }

    static Color ColorFor(Polarity p) =>
        p == Polarity.Positive ? ColorPositive :
        p == Polarity.Negative ? ColorNegative :
        ColorNeutral;

    // Пол/стены/потолок
    public static GameObject MakeFloor(Vector3 center, Vector3 size, Polarity polarity, string name = "Floor")
    {
        var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
        go.name = name;
        go.transform.position = center;
        go.transform.localScale = size;

        var rend = go.GetComponent<Renderer>();
        rend.sharedMaterial = MakeMaterial(ColorFor(polarity), polarity != Polarity.Neutral);

        if (polarity != Polarity.Neutral)
            go.AddComponent<MagneticBody>().polarity = polarity;

        return go;
    }

    public static GameObject MakeWall(Vector3 center, Vector3 size, Polarity polarity, string name = "Wall")
        => MakeFloor(center, size, polarity, name);

    public static GameObject MakeCeiling(Vector3 center, Vector3 size, Polarity polarity, string name = "Ceiling")
        => MakeFloor(center, size, polarity, name);

    // Подвижный блок
    public static GameObject MakeMovableBlock(Vector3 position, float size, Polarity polarity, string name = "MovableBlock")
    {
        var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
        go.name = name;
        go.transform.position = position;
        go.transform.localScale = Vector3.one * size;

        var mat = MakeMaterial(Color.Lerp(ColorMovable, ColorFor(polarity), 0.5f), true);
        go.GetComponent<Renderer>().sharedMaterial = mat;

        var rb = go.AddComponent<Rigidbody>();
        rb.mass = 2f;
        rb.linearDamping = 1.2f;
        rb.angularDamping = 2f;
        rb.interpolation = RigidbodyInterpolation.Interpolate;

        var mb = go.AddComponent<MagneticBody>();
        mb.polarity = polarity;
        mb.isMovable = true;

        return go;
    }

    // Плита давления
    public static PressurePlate MakePressurePlate(Vector3 position, Vector2 size, string name = "PressurePlate")
    {
        // Основание
        var root = new GameObject(name);
        root.transform.position = position;

        var baseGo = GameObject.CreatePrimitive(PrimitiveType.Cube);
        baseGo.name = name + "_Base";
        baseGo.transform.SetParent(root.transform, false);
        baseGo.transform.localPosition = new Vector3(0f, -0.05f, 0f);
        baseGo.transform.localScale = new Vector3(size.x, 0.1f, size.y);
        baseGo.GetComponent<Renderer>().sharedMaterial = MakeMaterial(new Color(0.3f, 0.3f, 0.32f));

        // Сама плита (визуальная) — проседает
        var plateGo = GameObject.CreatePrimitive(PrimitiveType.Cube);
        plateGo.name = name + "_Visual";
        plateGo.transform.SetParent(root.transform, false);
        plateGo.transform.localPosition = new Vector3(0f, 0.05f, 0f);
        plateGo.transform.localScale = new Vector3(size.x * 0.9f, 0.08f, size.y * 0.9f);
        plateGo.GetComponent<Renderer>().sharedMaterial = MakeMaterial(ColorPlate, true);
        // У визуальной части коллайдер не нужен (иначе игрок встанет выше, и триггер не сработает)
        Object.Destroy(plateGo.GetComponent<Collider>());

        // Триггер для детекта
        var trigger = new GameObject(name + "_Trigger");
        trigger.transform.SetParent(root.transform, false);
        trigger.transform.localPosition = new Vector3(0f, 0.2f, 0f);
        var bc = trigger.AddComponent<BoxCollider>();
        bc.isTrigger = true;
        bc.size = new Vector3(size.x * 0.9f, 0.4f, size.y * 0.9f);

        var plate = trigger.AddComponent<PressurePlate>();
        plate.plateVisual = plateGo.transform;
        plate.pressDepth = 0.06f;

        return plate;
    }

    // Дверь─────────
    public static Door MakeDoor(Vector3 position, Vector3 size, PressurePlate[] plates, Vector3 openOffset, string name = "Door")
    {
        var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
        go.name = name;
        go.transform.position = position;
        go.transform.localScale = size;
        go.GetComponent<Renderer>().sharedMaterial = MakeMaterial(ColorDoor);

        var door = go.AddComponent<Door>();
        door.openOffset = openOffset;
        door.animDuration = 0.8f;
        if (plates != null)
            door.requiredPlates = new System.Collections.Generic.List<PressurePlate>(plates);

        return door;
    }

    // Ловушка───────
    public static MagneticTrap MakeTrap(Vector3 position, Vector3 size, Polarity start, float interval, string name = "Trap")
    {
        var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
        go.name = name;
        go.transform.position = position;
        go.transform.localScale = size;

        // Коллайдер-триггер для knockback
        var col = go.GetComponent<Collider>();
        col.isTrigger = true;
        // Отдельный твёрдый коллайдер, чтобы об него можно было опираться при правильной полярности — НЕ нужен по логике ловушки,
        // поэтому оставим как чистый trigger.

        var mb = go.AddComponent<MagneticBody>();
        mb.polarity = start;
        mb.isMovable = false;

        var trap = go.AddComponent<MagneticTrap>();
        trap.startPolarity = start;
        trap.switchInterval = interval;

        return trap;
    }

    // Выход─────────
    public static LevelExit MakeExit(Vector3 position, Vector3 size, string name = "LevelExit")
    {
        var root = new GameObject(name);
        root.transform.position = position;

        // Визуал — «портал»-столб
        var visual = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        visual.name = name + "_Visual";
        visual.transform.SetParent(root.transform, false);
        visual.transform.localPosition = new Vector3(0f, size.y * 0.5f, 0f);
        visual.transform.localScale = new Vector3(size.x, size.y * 0.5f, size.z);
        visual.GetComponent<Renderer>().sharedMaterial = MakeMaterial(ColorExit, true);
        Object.Destroy(visual.GetComponent<Collider>());

        // Триггер
        var trig = root.AddComponent<BoxCollider>();
        trig.isTrigger = true;
        trig.size = new Vector3(size.x, size.y, size.z);
        trig.center = new Vector3(0f, size.y * 0.5f, 0f);

        var exit = root.AddComponent<LevelExit>();
        return exit;
    }

    // Декали / подсказки (3D-текст TMP)───────────────────────
    public static GameObject MakeHint(Vector3 position, string text, float fontSize = 3f, string name = "Hint")
    {
        var go = new GameObject(name);
        go.transform.position = position;
        var tmp = go.AddComponent<TMPro.TextMeshPro>();
        tmp.text = text;
        tmp.fontSize = fontSize;
        tmp.alignment = TMPro.TextAlignmentOptions.Center;
        tmp.color = new Color(1f, 0.95f, 0.75f);
        tmp.rectTransform.sizeDelta = new Vector2(12f, 6f);
        tmp.enableWordWrapping = true;
        // Подсветка-плашка за текстом для читаемости
        go.AddComponent<HintBillboard>();
        return go;
    }

    // Декоративная панель на полу (без магнитного компонента)
    public static GameObject MakeDecalFloor(Vector3 center, Vector3 size, Color color,
        bool emissive = true, string name = "Decal")
    {
        var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
        go.name = name;
        go.transform.position = center;
        go.transform.localScale = size;
        go.GetComponent<Renderer>().sharedMaterial = MakeMaterial(color, emissive);
        // Убираем коллайдер — чтобы не мешал стоять на плите/ходить
        Object.Destroy(go.GetComponent<Collider>());
        return go;
    }

    // Точечный свет─
    public static GameObject MakePointLight(Vector3 position, Color color,
        float intensity = 2.5f, float range = 12f, string name = "PointLight")
    {
        var go = new GameObject(name);
        go.transform.position = position;
        var light = go.AddComponent<Light>();
        light.type = LightType.Point;
        light.color = color;
        light.intensity = intensity;
        light.range = range;
        light.shadows = LightShadows.None; // дешево, без теней
        return go;
    }

    // Смертельная зона (kill-plane)───────────────────────────
    public static GameObject MakeKillZone(Vector3 center, Vector3 size, string name = "KillZone")
    {
        var go = new GameObject(name);
        go.transform.position = center;
        var bc = go.AddComponent<BoxCollider>();
        bc.size = size;
        bc.isTrigger = true;
        go.AddComponent<KillZone>();
        return go;
    }
}
