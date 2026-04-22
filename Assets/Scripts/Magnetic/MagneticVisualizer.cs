using UnityEngine;


/// Визуализирует магнитные силовые линии между игроком и ближайшими объектами.
/// 
/// Использование без VFX Graph (LineRenderer-версия):
/// - Добавь на объект игрока.
/// - Назначь linePrefab (объект с LineRenderer, два вертекса).
/// - Скрипт создаёт/переиспользует LineRenderer'ы из пула.
///
/// Если хочешь использовать VFX Graph — прикрепи VFXMagneticFieldLines.vfx
/// и включи флаг useVFX = true.

public class MagneticVisualizer : MonoBehaviour
{
    [Header("Line Renderer Mode")]
    [Tooltip("Префаб с компонентом LineRenderer (два вершины)")]
    public GameObject linePrefab;
    [Tooltip("Цвет линии притяжения")]
    public Color attractionColor = new Color(0.1f, 0.4f, 1f, 0.8f);
    [Tooltip("Цвет линии отталкивания")]
    public Color repulsionColor  = new Color(1f, 0.2f, 0.1f, 0.8f);
    [Tooltip("Показывать только объекты ближе этого расстояния")]
    public float showDistance = 8f;

    private MagneticForceCalculator _magCalc;
    private LineRenderer[] _pool;
    private const int POOL_SIZE = 16;

    void Awake()
    {
        _magCalc = GetComponent<MagneticForceCalculator>();

        // Инициализируем пул LineRenderer'ов
        _pool = new LineRenderer[POOL_SIZE];
        for (int i = 0; i < POOL_SIZE; i++)
        {
            if (linePrefab == null) break;
            GameObject go = Instantiate(linePrefab, transform);
            go.name = $"MagLine_{i}";
            _pool[i] = go.GetComponent<LineRenderer>();
            _pool[i].positionCount = 2;
            go.SetActive(false);
        }
    }

    void LateUpdate()
    {
        if (_pool == null || linePrefab == null) return;

        // Скрываем все
        foreach (var lr in _pool)
            if (lr) lr.gameObject.SetActive(false);

        var interactions = _magCalc.ActiveInteractions;
        int idx = 0;

        foreach (var inter in interactions)
        {
            if (idx >= POOL_SIZE) break;
            if (inter.distance > showDistance) continue;
            if (inter.target == null) continue;

            LineRenderer lr = _pool[idx];
            if (lr == null) continue;

            lr.gameObject.SetActive(true);
            lr.SetPosition(0, transform.position);
            lr.SetPosition(1, inter.target.position);

            Color c = inter.isAttraction ? attractionColor : repulsionColor;
            // Прозрачность зависит от расстояния
            c.a = Mathf.Lerp(0.8f, 0.1f, inter.distance / showDistance);
            lr.startColor = c;
            lr.endColor   = c;

            idx++;
        }
    }
}
