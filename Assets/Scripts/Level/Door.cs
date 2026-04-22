using System.Collections;
using System.Collections.Generic;
using UnityEngine;


/// Дверь, открывающаяся при активации ВСЕХ связанных PressurePlate.
/// 
/// Как настроить:
/// 1. Добавить Door на объект двери.
/// 2. В requiredPlates добавить все кнопки, которые должны быть нажаты.
/// 3. Указать openOffset — куда дверь сдвигается при открытии (например, Vector3.up * 3).
/// 4. Каждая PressurePlate сама вызовет UpdateDoorState через событие OnActivated/OnDeactivated.
///    Либо кнопки добавить в инспекторе, а дверь сама подпишется.

public class Door : MonoBehaviour
{
    [Header("Required Plates")]
    [Tooltip("Все PressurePlate, которые нужно нажать для открытия")]
    public List<PressurePlate> requiredPlates = new List<PressurePlate>();

    [Header("Animation")]
    [Tooltip("Смещение двери при открытии в мировых координатах (например Vector3.up * 3)")]
    public Vector3 openOffset = new Vector3(0, 3, 0);
    [Tooltip("Время анимации открытия/закрытия")]
    public float animDuration = 1f;

    [Header("Behaviour")]
    [Tooltip("Если true — дверь остаётся открытой после первого открытия и больше не закрывается")]
    public bool latchOpen = true;

    [Header("State")]
    [SerializeField] private bool _isOpen = false;
    private bool _latched = false;

    private Vector3 _closedPos;
    private Vector3 _openPos;
    private Coroutine _anim;

    void Start()
    {
        _closedPos = transform.position;
        _openPos   = _closedPos + openOffset;

        // Подписываемся на все кнопки
        foreach (var plate in requiredPlates)
        {
            if (plate == null) continue;
            plate.OnActivated.AddListener(CheckAllPlates);
            plate.OnDeactivated.AddListener(CheckAllPlates);
        }
    }

    void OnDestroy()
    {
        foreach (var plate in requiredPlates)
        {
            if (plate == null) continue;
            plate.OnActivated.RemoveListener(CheckAllPlates);
            plate.OnDeactivated.RemoveListener(CheckAllPlates);
        }
    }

    public void CheckAllPlates()
    {
        // Если дверь уже «защёлкнута» в открытом состоянии — плиты больше ни на что не влияют.
        if (_latched) return;

        bool allActive = true;
        foreach (var plate in requiredPlates)
        {
            if (plate == null || !plate.IsActive)
            {
                allActive = false;
                break;
            }
        }

        if (allActive && !_isOpen) Open();
        else if (!allActive && _isOpen && !latchOpen) Close();
    }

    public void Open()
    {
        _isOpen = true;
        if (latchOpen) _latched = true;
        if (_anim != null) StopCoroutine(_anim);
        _anim = StartCoroutine(AnimateDoor(_openPos));
    }

    public void Close()
    {
        _isOpen = false;
        if (_anim != null) StopCoroutine(_anim);
        _anim = StartCoroutine(AnimateDoor(_closedPos));
    }

    IEnumerator AnimateDoor(Vector3 target)
    {
        Vector3 start = transform.position;
        float elapsed = 0f;
        while (elapsed < animDuration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.SmoothStep(0f, 1f, elapsed / animDuration);
            transform.position = Vector3.Lerp(start, target, t);
            yield return null;
        }
        transform.position = target;
    }
}
