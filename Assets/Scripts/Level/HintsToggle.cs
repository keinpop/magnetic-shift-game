using UnityEngine;


/// Глобальный переключатель видимости всех 3D-подсказок уровня по клавише [H].
/// Спавнится один раз в сцене (LevelBuilderBase.Awake) и слушает клавишу
/// каждый кадр. При нажатии инвертирует HintBillboard.HintsVisible —
/// все подсказки в мире сразу включаются/выключаются.

public class HintsToggle : MonoBehaviour
{
    [Tooltip("Клавиша переключения видимости подсказок")]
    public KeyCode toggleKey = KeyCode.H;

    void Update()
    {
        if (Input.GetKeyDown(toggleKey))
            HintBillboard.HintsVisible = !HintBillboard.HintsVisible;
    }
}
