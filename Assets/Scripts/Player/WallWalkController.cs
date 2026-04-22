using UnityEngine;


/// Определяет, есть ли рядом притягивающая поверхность (стена/потолок),
/// и рассчитывает "локальный верх" игрока (нормаль поверхности).
///
/// ВАЖНО: сам НЕ крутит transform.rotation — это делает FirstPersonController,
/// который берёт LocalUp и строит rotation так, чтобы не драться с мышкой.

[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(PlayerPolarityController))]
public class WallWalkController : MonoBehaviour
{
    [Header("Wall Walk Settings")]
    [Tooltip("Дальность поиска притягивающей поверхности")]
    public float surfaceDetectRange = 1.8f;

    [Tooltip("Скорость плавного перехода local-up")]
    public float orientationLerpSpeed = 8f;

    [Tooltip("Слой поверхностей (Everything по умолчанию — фильтруется наличием MagneticBody)")]
    public LayerMask surfaceLayer = ~0;

    [Header("Gravity")]
    [Tooltip("Сила гравитации вдоль -LocalUp во время wall-walk")]
    public float wallWalkGravity = 18f;

    [Tooltip("Дополнительная «прижимающая» сила к поверхности во время wall-walk")]
    public float stickForce = 12f;

    [Header("State (read-only)")]
    [SerializeField] private bool _isWallWalking = false;
    [SerializeField] private Vector3 _localUp = Vector3.up;

    public bool IsWallWalking => _isWallWalking;
    public Vector3 LocalUp => _localUp;
    public Vector3 StickNormal { get; private set; } = Vector3.up;

    private Rigidbody _rb;
    private PlayerPolarityController _polarityCtrl;
    private Vector3 _targetLocalUp = Vector3.up;

    // Шесть направлений поиска (в ЛОКАЛЬНЫХ координатах игрока)
    private static readonly Vector3[] _localRayDirs =
    {
        Vector3.down, Vector3.up,
        Vector3.left, Vector3.right,
        Vector3.forward, Vector3.back
    };

    void Awake()
    {
        _rb = GetComponent<Rigidbody>();
        _polarityCtrl = GetComponent<PlayerPolarityController>();
    }

    void FixedUpdate()
    {
        DetectAttractedSurface();

        // Плавный переход локального верха
        _localUp = Vector3.Slerp(_localUp, _targetLocalUp, Time.fixedDeltaTime * orientationLerpSpeed);

        if (_isWallWalking)
        {
            _rb.useGravity = false;
            // Искусственная гравитация вдоль -LocalUp + прилипание к поверхности
            _rb.AddForce(-_localUp * wallWalkGravity, ForceMode.Acceleration);
            _rb.AddForce(-StickNormal * stickForce, ForceMode.Acceleration);
        }
        else
        {
            _rb.useGravity = true;
        }
    }

    private static readonly RaycastHit[] _raycastBuffer = new RaycastHit[8];

    void DetectAttractedSurface()
    {
        bool found = false;
        Vector3 bestNormal = Vector3.up;
        float bestDist = float.MaxValue;

        for (int i = 0; i < _localRayDirs.Length; i++)
        {
            Vector3 worldDir = transform.TransformDirection(_localRayDirs[i]);
            // Стартуем луч чуть снаружи капсулы игрока, чтобы не ловить свой же коллайдер
            Vector3 origin = transform.position + worldDir * 0.55f;

            int count = Physics.RaycastNonAlloc(origin, worldDir, _raycastBuffer,
                surfaceDetectRange, surfaceLayer, QueryTriggerInteraction.Ignore);

            for (int h = 0; h < count; h++)
            {
                var hit = _raycastBuffer[h];
                if (hit.transform == transform) continue;
                if (hit.transform.IsChildOf(transform)) continue;

                MagneticBody mb = hit.collider.GetComponentInParent<MagneticBody>();
                if (mb == null || mb.polarity == Polarity.Neutral) continue;
                if (mb.isMovable) continue;

                bool isAttraction = mb.polarity != _polarityCtrl.CurrentPolarity;
                if (!isAttraction) continue;

                // Пол (нормаль вверх по миру) — не считаем wall-walk-поверхностью
                if (Vector3.Dot(hit.normal, Vector3.up) > 0.7f) continue;

                if (hit.distance >= bestDist) continue;

                bestDist = hit.distance;
                bestNormal = hit.normal;
                found = true;
                break;
            }
        }

        _isWallWalking = found;
        _targetLocalUp = found ? bestNormal : Vector3.up;
        StickNormal = found ? bestNormal : Vector3.up;
    }
}
