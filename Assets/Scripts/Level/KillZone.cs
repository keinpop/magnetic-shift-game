using UnityEngine;


/// Триггер-зона, перезапускающая уровень при входе игрока
/// (используется как «лава» или «пропасть» в уровнях).

public class KillZone : MonoBehaviour
{
    void OnTriggerEnter(Collider other)
    {
        var fp = other.GetComponentInParent<FirstPersonController>();
        if (fp == null) return;
        GameManager.RestartCurrentLevel();
    }
}
