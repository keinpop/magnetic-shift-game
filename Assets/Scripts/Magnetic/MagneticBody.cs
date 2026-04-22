using UnityEngine;


/// Компонент магнитной полярности. Прикрепляется ко ВСЕМ магнитным объектам.
/// - Статичные платформы/стены: isMovable = false
/// - Подвижные блоки-головоломки: isMovable = true (требует Rigidbody)

public enum Polarity { Positive, Negative, Neutral }

public class MagneticBody : MonoBehaviour
{
    [Header("Magnetic Settings")]
    [Tooltip("Полярность этого объекта (Positive=+, Negative=-, Neutral=нет реакции)")]
    public Polarity polarity = Polarity.Positive;

    [Tooltip("Если true — объект реагирует на притяжение/отталкивание силами (нужен Rigidbody)")]
    public bool isMovable = false;

    [HideInInspector]
    public Rigidbody rb;

    void Awake()
    {
        if (isMovable)
        {
            rb = GetComponent<Rigidbody>();
            if (rb == null)
                Debug.LogWarning($"[MagneticBody] {name}: isMovable=true, но Rigidbody не найден!");
        }
    }
}
