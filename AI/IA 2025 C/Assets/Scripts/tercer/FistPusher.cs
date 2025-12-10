using UnityEngine;

public class FistPusher : MonoBehaviour
{
    [Tooltip("Punto hacia el que se empuja al jugador (normalmente el centro de la arena).")]
    public Transform centerPoint;

    [Tooltip("Fuerza del empuje hacia el centro.")]
    public float pushForce = 8f;

    private void OnTriggerStay(Collider other)
    {
        // ¿Es el jugador?
        PlayerRBController player = other.GetComponent<PlayerRBController>();
        if (player == null)
            return;

        if (centerPoint == null)
            return;

        // Dirección desde el jugador hacia el centro, solo en XZ
        Vector3 dir = centerPoint.position - other.transform.position;
        dir.y = 0f;
        dir = dir.normalized;

        // Mandamos el empuje al script del jugador
        player.AddPush(dir * pushForce);
    }
}