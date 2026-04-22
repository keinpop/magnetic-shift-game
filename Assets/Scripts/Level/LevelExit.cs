using UnityEngine;


/// Триггер выхода с уровня. Ставим BoxCollider с isTrigger=true.
/// При входе игрока вызывает GameManager.CompleteLevel().

[RequireComponent(typeof(Collider))]
public class LevelExit : MonoBehaviour
{
    [Tooltip("Нужны ли активированные плиты для выхода")]
    public PressurePlate[] requiredPlates;

    [Tooltip("Сколько нужно плит активно (если нужны все — оставить 0 и скрипт возьмёт все)")]
    public int requiredCount = 0;

    private bool _completed;

    void Reset()
    {
        var col = GetComponent<Collider>();
        if (col != null) col.isTrigger = true;
    }

    void OnTriggerEnter(Collider other)
    {
        if (_completed) return;
        if (other.attachedRigidbody == null) return;
        if (other.GetComponentInParent<FirstPersonController>() == null) return;

        if (!PlatesReady()) return;

        _completed = true;
        GameManager.CompleteLevel();
    }

    bool PlatesReady()
    {
        if (requiredPlates == null || requiredPlates.Length == 0) return true;
        int needed = requiredCount > 0 ? requiredCount : requiredPlates.Length;
        int active = 0;
        foreach (var p in requiredPlates)
            if (p != null && p.IsActive) active++;
        return active >= needed;
    }
}
