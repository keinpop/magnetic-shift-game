using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;


/// Кнопка давления. Активируется, когда на ней стоит блок или игрок.
/// Можно соединить несколько кнопок с одной дверью через Door.requiredPlates.
///
/// Физический триггер: создать дочерний коллайдер-куб с isTrigger=true.
/// Или назначить plateCollider в инспекторе.

public class PressurePlate : MonoBehaviour
{
    [Header("Events")]
    public UnityEvent OnActivated = new UnityEvent();
    public UnityEvent OnDeactivated = new UnityEvent();

    [Header("Visual")]
    [Tooltip("Меш/объект кнопки, который опускается при нажатии")]
    public Transform plateVisual;
    [Tooltip("Смещение опускания кнопки при нажатии")]
    public float pressDepth = 0.05f;

    public bool IsActive { get; private set; } = false;

    private HashSet<Collider> _collidersOn = new HashSet<Collider>();
    private Vector3 _restPosition;

    void Start()
    {
        if (plateVisual != null)
            _restPosition = plateVisual.localPosition;
    }

    void OnTriggerEnter(Collider other)
    {
        // Игнорируем триггеры (например, зоны ловушек)
        if (other.isTrigger) return;

        _collidersOn.Add(other);
        UpdateState();
    }

    void OnTriggerExit(Collider other)
    {
        _collidersOn.Remove(other);
        UpdateState();
    }

    void UpdateState()
    {
        bool newState = _collidersOn.Count > 0;

        if (newState == IsActive) return;

        IsActive = newState;

        if (plateVisual != null)
        {
            plateVisual.localPosition = IsActive
                ? _restPosition + Vector3.down * pressDepth
                : _restPosition;
        }

        if (IsActive) OnActivated.Invoke();
        else          OnDeactivated.Invoke();
    }
}
