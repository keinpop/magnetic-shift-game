using UnityEngine;
using UnityEngine.Events;


/// Управляет текущей полярностью игрока.
/// Нажатие Q переключает полярность между Positive и Negative.
/// Рассылает событие OnPolarityChanged всем подписчикам (HUD, JumpBooster, VFX).

public class PlayerPolarityController : MonoBehaviour
{
    [Header("Settings")]
    [Tooltip("Клавиша переключения полярности")]
    public KeyCode switchKey = KeyCode.Q;

    [Tooltip("Минимальный интервал между переключениями (анти-спам)")]
    public float switchCooldown = 0.15f;

    [Header("Current State (read-only)")]
    [SerializeField] private Polarity _currentPolarity = Polarity.Negative;

    public Polarity CurrentPolarity => _currentPolarity;

    /// Срабатывает при каждом переключении полярности (в т.ч. в Start)
    public UnityEvent<Polarity> OnPolarityChanged = new UnityEvent<Polarity>();

    private float _lastSwitchTime = -999f;

    void Start()
    {
        // Стартовая синхронизация подписчиков
        OnPolarityChanged.Invoke(_currentPolarity);
    }

    void Update()
    {
        if (Input.GetKeyDown(switchKey) && Time.time - _lastSwitchTime >= switchCooldown)
            SwitchPolarity();
    }

    public void SwitchPolarity()
    {
        _lastSwitchTime = Time.time;
        _currentPolarity = (_currentPolarity == Polarity.Positive)
            ? Polarity.Negative
            : Polarity.Positive;

        OnPolarityChanged.Invoke(_currentPolarity);
    }

    /// Задать полярность напрямую (например из скрипта-ловушки)
    public void SetPolarity(Polarity p)
    {
        if (_currentPolarity == p) return;
        _currentPolarity = p;
        _lastSwitchTime = Time.time;
        OnPolarityChanged.Invoke(_currentPolarity);
    }
}
