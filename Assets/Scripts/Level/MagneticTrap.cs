using System.Collections;
using UnityEngine;


/// Магнитная ловушка с чередующейся полярностью.
/// Периодически переключает полярность своего MagneticBody
/// и визуально пульсирует (emission).
///
/// Настройка:
/// - Требует MagneticBody (isMovable=false).
/// - switchInterval — период смены полярности.
/// - damagePerSecond — сила толчка игрока при прямом контакте (0 = нет).

[RequireComponent(typeof(MagneticBody))]
public class MagneticTrap : MonoBehaviour
{
    [Header("Trap Settings")]
    [Tooltip("Интервал переключения полярности (секунды)")]
    public float switchInterval = 1.5f;

    [Tooltip("Начинать с этой полярности")]
    public Polarity startPolarity = Polarity.Positive;

    [Tooltip("Сила толчка игрока при прямом контакте (0 = нет урона)")]
    public float knockbackForce = 8f;

    [Tooltip("Максимально допустимый knockback (клампинг)")]
    public float maxKnockback = 12f;

    [Header("Visuals")]
    public Color positiveColor = new Color(1f, 0.25f, 0.25f);
    public Color negativeColor = new Color(0.25f, 0.45f, 1f);

    private MagneticBody _mb;
    private Renderer _renderer;
    private MaterialPropertyBlock _mpb;

    void Start()
    {
        _mb = GetComponent<MagneticBody>();
        _renderer = GetComponent<Renderer>();
        _mb.polarity = startPolarity;
        _mpb = new MaterialPropertyBlock();
        UpdateVisuals();
        StartCoroutine(SwitchRoutine());
    }

    IEnumerator SwitchRoutine()
    {
        while (true)
        {
            yield return new WaitForSeconds(switchInterval);
            _mb.polarity = (_mb.polarity == Polarity.Positive)
                ? Polarity.Negative
                : Polarity.Positive;
            UpdateVisuals();
        }
    }

    void UpdateVisuals()
    {
        if (_renderer == null) return;
        Color c = (_mb.polarity == Polarity.Positive) ? positiveColor : negativeColor;
        _renderer.GetPropertyBlock(_mpb);
        _mpb.SetColor("_Color", c);
        _mpb.SetColor("_BaseColor", c);
        _mpb.SetColor("_EmissionColor", c * 0.6f);
        _renderer.SetPropertyBlock(_mpb);
    }

    void OnTriggerStay(Collider other)
    {
        if (knockbackForce <= 0f) return;
        Rigidbody rb = other.attachedRigidbody;
        if (rb == null) return;

        Vector3 dir = (other.transform.position - transform.position);
        if (dir.sqrMagnitude < 0.001f) dir = Vector3.up;
        dir.Normalize();

        // Сила в секунду, масштабируется на fixedDeltaTime
        float mag = Mathf.Min(knockbackForce, maxKnockback);
        rb.AddForce(dir * mag, ForceMode.Acceleration);
    }
}
