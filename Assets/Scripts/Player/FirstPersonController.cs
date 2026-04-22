using UnityEngine;


/// Контроллер от первого лица, учитывающий локальный верх (wall-walk).
/// - Движение в плоскости, перпендикулярной LocalUp.
/// - Прыжок вдоль +LocalUp.
/// - Мышь: yaw крутит тело вокруг LocalUp, pitch — только камеру.
/// - Rotation строится целиком в этом контроллере — чтобы ничто не дралось друг с другом.

[RequireComponent(typeof(Rigidbody))]
public class FirstPersonController : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 5f;
    public float acceleration = 12f;
    public float jumpForce = 7f;
    public float airControl = 0.4f;

    [Header("Mouse Look")]
    public float mouseSensitivity = 2f;
    public Transform cameraHolder;

    [Header("Ground Check")]
    public LayerMask groundLayer = ~0;
    public float groundCheckRadius = 0.35f;
    public float groundCheckOffset = 0.9f;
    public float groundCheckExtra = 0.15f;

    [Header("Controls")]
    public KeyCode jumpKey = KeyCode.Space;
    public KeyCode interactKey = KeyCode.E;
    public KeyCode pauseKey = KeyCode.Escape;

    private Rigidbody _rb;
    private WallWalkController _wallWalk;
    private float _yaw;
    private float _pitch;
    private bool _isGrounded;
    private bool _isPaused;

    public bool IsGrounded => _isGrounded;
    public bool IsPaused => _isPaused;
    public Vector3 LocalUp => _wallWalk != null ? _wallWalk.LocalUp : Vector3.up;

    void Awake()
    {
        _rb = GetComponent<Rigidbody>();
        _wallWalk = GetComponent<WallWalkController>();
        _rb.freezeRotation = true;
        _rb.interpolation = RigidbodyInterpolation.Interpolate;
        _rb.collisionDetectionMode = CollisionDetectionMode.Continuous;
    }

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        if (_isPaused) { HandlePause(); return; }
        HandleMouseLook();
        HandleJumpInput();
        HandleInteract();
        HandlePause();
    }

    void FixedUpdate()
    {
        if (_isPaused) return;
        CheckGrounded();
        HandleMovement();
        ApplyBodyRotation();
    }

    // Мышь
    void HandleMouseLook()
    {
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity;

        _yaw += mouseX;
        _pitch = Mathf.Clamp(_pitch - mouseY, -85f, 85f);

        if (cameraHolder != null)
            cameraHolder.localEulerAngles = new Vector3(_pitch, 0f, 0f);
    }

    // Собираем ориентацию игрока от LocalUp + yaw — один раз, без конфликтов
    void ApplyBodyRotation()
    {
        Vector3 up = LocalUp.sqrMagnitude > 0.001f ? LocalUp.normalized : Vector3.up;

        // Текущий forward проецируем на плоскость, перпендикулярную up
        Vector3 fwd = Vector3.ProjectOnPlane(transform.forward, up);
        if (fwd.sqrMagnitude < 0.001f)
            fwd = Vector3.ProjectOnPlane(Vector3.forward, up);
        fwd.Normalize();

        Quaternion baseRot = Quaternion.LookRotation(fwd, up);
        Quaternion yawRot = Quaternion.AngleAxis(_yaw, up);
        // yaw интегрируем «инкрементально», без накопления дрейфа:
        _yaw = 0f;

        Quaternion targetRot = yawRot * baseRot;
        _rb.MoveRotation(Quaternion.Slerp(_rb.rotation, targetRot, 0.9f));
    }

    // Движение
    void HandleMovement()
    {
        float h = Input.GetAxisRaw("Horizontal");
        float v = Input.GetAxisRaw("Vertical");
        Vector3 input = new Vector3(h, 0f, v);
        if (input.sqrMagnitude > 1f) input.Normalize();

        Vector3 up = LocalUp;
        Vector3 fwd = Vector3.ProjectOnPlane(transform.forward, up).normalized;
        // Unity-LHS: Cross(up, fwd) = Cross(+Y,+Z) = +X → правый вектор.
        Vector3 right = Vector3.Cross(up, fwd).normalized;

        Vector3 desired = (fwd * input.z + right * input.x) * moveSpeed;

        // Проецируем текущую скорость на локальную плоскость
        Vector3 vel = _rb.linearVelocity;
        Vector3 verticalVel = Vector3.Project(vel, up);
        Vector3 planarVel = vel - verticalVel;

        Vector3 delta = desired - planarVel;
        float control = _isGrounded ? 1f : airControl;
        _rb.AddForce(delta * acceleration * control, ForceMode.Acceleration);
    }

    // прыжок
    void HandleJumpInput()
    {
        if (!Input.GetKeyDown(jumpKey)) return;
        if (!_isGrounded) return;

        Vector3 up = LocalUp;
        // Обнуляем компоненту скорости вдоль up, чтобы прыжок был стабильным
        Vector3 vel = _rb.linearVelocity;
        Vector3 planar = vel - Vector3.Project(vel, up);
        _rb.linearVelocity = planar;
        _rb.AddForce(up * jumpForce, ForceMode.Impulse);
        _isGrounded = false;
    }

    // Проверка земли
    void CheckGrounded()
    {
        // Проверяем сферу чуть ниже "ног" капсулы, чтобы не пересекаться с собственным коллайдером
        Vector3 down = -LocalUp;
        Vector3 feet = transform.position + down * (groundCheckOffset + groundCheckExtra);
        var hits = Physics.OverlapSphere(feet, groundCheckRadius, groundLayer, QueryTriggerInteraction.Ignore);
        _isGrounded = false;
        for (int i = 0; i < hits.Length; i++)
        {
            if (hits[i].transform == transform) continue;
            if (hits[i].transform.IsChildOf(transform)) continue;
            _isGrounded = true;
            break;
        }
    }

    // Взаимодействие
    void HandleInteract()
    {
        if (!Input.GetKeyDown(interactKey)) return;
        Transform origin = cameraHolder != null ? cameraHolder : transform;
        if (Physics.Raycast(origin.position, origin.forward, out RaycastHit hit, 3f))
            hit.collider.SendMessage("OnInteract", SendMessageOptions.DontRequireReceiver);
    }

    // Пауза
    void HandlePause()
    {
        if (!Input.GetKeyDown(pauseKey)) return;
        SetPaused(!_isPaused);
    }

    public void SetPaused(bool paused)
    {
        _isPaused = paused;
        Time.timeScale = paused ? 0f : 1f;
        Cursor.lockState = paused ? CursorLockMode.None : CursorLockMode.Locked;
        Cursor.visible = paused;

        var hud = FindFirstObjectByType<PolarityHUD>();
        if (hud != null) hud.ShowPauseMenu(paused);
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = _isGrounded ? Color.green : Color.red;
        Vector3 down = Application.isPlaying ? -LocalUp : Vector3.down;
        Gizmos.DrawWireSphere(transform.position + down * (groundCheckOffset + groundCheckExtra), groundCheckRadius);
    }
}
