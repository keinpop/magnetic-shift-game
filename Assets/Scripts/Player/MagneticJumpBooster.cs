using UnityEngine;


/// Магнитный прыжок (буст).
/// Когда игрок переключает полярность и оказывается на поверхности
/// с той же полярностью — он получает мощный импульс вдоль LocalUp
/// (одинаковые полярности отталкиваются).
///
/// Использование:
/// - На игроке должны быть PlayerPolarityController и FirstPersonController.
/// - Скрипт подписывается на OnPolarityChanged в Start.

[RequireComponent(typeof(PlayerPolarityController))]
[RequireComponent(typeof(Rigidbody))]
public class MagneticJumpBooster : MonoBehaviour
{
    [Header("Boost Settings")]
    [Tooltip("Сила буст-импульса")]
    public float boostForce = 16f;

    [Tooltip("Дальность поиска поверхности под ногами")]
    public float surfaceCheckDistance = 1.4f;

    [Tooltip("Радиус сферы проверки поверхности")]
    public float surfaceCheckRadius = 0.3f;

    [Tooltip("Кулдаун между бустами, чтобы нельзя было закачиваться в бесконечность")]
    public float cooldown = 0.35f;

    [Tooltip("Слой поверхностей (Everything — фильтруется наличием MagneticBody)")]
    public LayerMask surfaceLayer = ~0;

    [Header("State (read-only)")]
    [SerializeField] private float _lastBoostTime = -999f;

    private PlayerPolarityController _polarity;
    private FirstPersonController _fps;
    private Rigidbody _rb;

    void Awake()
    {
        _polarity = GetComponent<PlayerPolarityController>();
        _fps = GetComponent<FirstPersonController>();
        _rb = GetComponent<Rigidbody>();
    }

    void Start()
    {
        _polarity.OnPolarityChanged.AddListener(OnPolarityChanged);
    }

    void OnDestroy()
    {
        if (_polarity != null)
            _polarity.OnPolarityChanged.RemoveListener(OnPolarityChanged);
    }

    void OnPolarityChanged(Polarity p)
    {
        if (Time.time - _lastBoostTime < cooldown) return;

        Vector3 up = _fps != null ? _fps.LocalUp : Vector3.up;
        Vector3 down = -up;
        Vector3 feet = transform.position + down * surfaceCheckDistance;

        // Ищем все коллайдеры у ног (не-собственные)
        var hits = Physics.OverlapSphere(feet, surfaceCheckRadius, surfaceLayer, QueryTriggerInteraction.Ignore);
        MagneticBody mb = null;
        for (int i = 0; i < hits.Length; i++)
        {
            if (hits[i].transform == transform) continue;
            if (hits[i].transform.IsChildOf(transform)) continue;
            var candidate = hits[i].GetComponentInParent<MagneticBody>();
            if (candidate == null || candidate.polarity == Polarity.Neutral) continue;
            mb = candidate;
            break;
        }
        if (mb == null) return;
        if (mb.polarity != p) return; // нужен match с полом

        _lastBoostTime = Time.time;

        // Обнуляем вертикальную скорость и даём импульс
        Vector3 vel = _rb.linearVelocity;
        Vector3 planar = vel - Vector3.Project(vel, up);
        _rb.linearVelocity = planar;
        _rb.AddForce(up * boostForce, ForceMode.Impulse);
    }
}
