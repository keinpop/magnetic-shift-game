using System.Collections.Generic;
using UnityEngine;


/// Ядро магнитной физики.
/// В FixedUpdate находит все MagneticBody в радиусе maxRange,
/// вычисляет силу F = k * sign / d² и применяет AddForce.
///
/// Ключевые правила:
/// - Сила НЕ применяется на расстоянии < minDistance (чтобы не дёргать игрока от пола, на котором он стоит).
/// - Сила НЕ применяется сквозь нейтральные стены (raycast-LoS).
/// - Работает через слой, но по умолчанию magneticLayer = Everything и мы фильтруем по наличию MagneticBody.

[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(PlayerPolarityController))]
public class MagneticForceCalculator : MonoBehaviour
{
    [Header("Force Parameters")]
    [Tooltip("Константа силы k в формуле F = k / d²")]
    public float forceConstant = 40f;

    [Tooltip("Максимальная применяемая сила (ограничение сверху)")]
    public float maxForce = 25f;

    [Tooltip("Радиус поиска магнитных объектов")]
    public float maxRange = 10f;

    [Tooltip("Минимальное расстояние, с которого начинает работать магнетизм (чтобы пол под ногами не трепал игрока)")]
    public float minDistance = 1.3f;

    [Header("Layers / LoS")]
    [Tooltip("На каком слое искать объекты. Everything по умолчанию — фильтрация идёт по компоненту MagneticBody")]
    public LayerMask magneticLayer = ~0;

    [Tooltip("Игнорировать силу, если между игроком и объектом есть нейтральная стена")]
    public bool requireLineOfSight = true;

    [Tooltip("Слои-препятствия для LoS (нейтральные стены)")]
    public LayerMask losBlockers = ~0;

    // Список объектов, с которыми взаимодействуем (для Visualizer/HUD)
    public List<MagneticInteraction> ActiveInteractions { get; private set; } = new List<MagneticInteraction>();

    private Rigidbody _rb;
    private PlayerPolarityController _polarityCtrl;

    // Переиспользуемый буфер — чтобы не алоцировать каждый кадр
    private readonly Collider[] _hits = new Collider[64];

    void Awake()
    {
        _rb = GetComponent<Rigidbody>();
        _polarityCtrl = GetComponent<PlayerPolarityController>();
    }

    void FixedUpdate()
    {
        ActiveInteractions.Clear();

        int count = Physics.OverlapSphereNonAlloc(transform.position, maxRange, _hits, magneticLayer, QueryTriggerInteraction.Ignore);

        for (int i = 0; i < count; i++)
        {
            Collider col = _hits[i];
            if (col == null) continue;

            MagneticBody mb = col.GetComponentInParent<MagneticBody>();
            if (mb == null || mb.polarity == Polarity.Neutral) continue;
            if (mb.gameObject == gameObject) continue;

            Vector3 targetPoint = col.bounds.ClosestPoint(transform.position);
            Vector3 toObject = targetPoint - transform.position;
            float dist = toObject.magnitude;
            if (dist < minDistance) continue;

            // LoS: луч от игрока до точки на коллайдере. Если первый hit — не наш объект, сквозь стену силу не пускаем.
            if (requireLineOfSight && dist > 0.1f)
            {
                if (Physics.Raycast(transform.position, toObject.normalized, out RaycastHit losHit, dist + 0.05f, losBlockers, QueryTriggerInteraction.Ignore))
                {
                    if (losHit.collider != col && !losHit.collider.transform.IsChildOf(mb.transform) && losHit.collider.transform != mb.transform)
                        continue;
                }
            }

            // Одинаковые полярности → отталкивание (sign = -1)
            // Разные → притяжение (sign = +1)
            float sign = (_polarityCtrl.CurrentPolarity == mb.polarity) ? -1f : 1f;

            float rawForce = forceConstant * sign / (dist * dist);
            float clampedForce = Mathf.Clamp(rawForce, -maxForce, maxForce);

            Vector3 forceDir = toObject / dist; // normalized

            _rb.AddForce(forceDir * clampedForce, ForceMode.Force);

            if (mb.isMovable && mb.rb != null)
                mb.rb.AddForce(-forceDir * clampedForce, ForceMode.Force);

            ActiveInteractions.Add(new MagneticInteraction
            {
                target = mb.transform,
                isAttraction = sign > 0f,
                distance = dist
            });
        }
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, maxRange);
        Gizmos.color = new Color(1f, 0.5f, 0f, 0.5f);
        Gizmos.DrawWireSphere(transform.position, minDistance);
    }
}

/// Данные одного магнитного взаимодействия (для VFX/UI)
public struct MagneticInteraction
{
    public Transform target;
    public bool isAttraction;
    public float distance;
}
