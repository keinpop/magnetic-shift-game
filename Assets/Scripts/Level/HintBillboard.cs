using UnityEngine;


/// Поворачивает 3D-текст подсказки лицом к камере игрока каждый кадр и
/// скрывает его, если глобальный флаг HintsVisible == false.
/// TMP 3D читается со стороны -Z, поэтому ориентируем +Z объекта от камеры.

public class HintBillboard : MonoBehaviour
{
    /// <summary>
    /// Глобальная видимость всех подсказок в мире. Переключается из HintsToggle.
    /// </summary>
    public static bool HintsVisible = true;

    private Camera _cam;
    private Renderer _renderer;

    void Start()
    {
        _cam = Camera.main;
        _renderer = GetComponent<Renderer>();
    }

    void LateUpdate()
    {
        if (_renderer != null && _renderer.enabled != HintsVisible)
            _renderer.enabled = HintsVisible;

        if (!HintsVisible) return;

        if (_cam == null || !_cam.isActiveAndEnabled)
        {
            _cam = Camera.main;
            if (_cam == null) return;
        }

        Vector3 away = transform.position - _cam.transform.position;
        away.y = 0f;
        if (away.sqrMagnitude < 0.0001f) return;
        transform.rotation = Quaternion.LookRotation(away.normalized, Vector3.up);
    }
}
