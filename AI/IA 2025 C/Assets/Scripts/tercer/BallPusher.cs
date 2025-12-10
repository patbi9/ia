using UnityEngine;

public class BallPusher : MonoBehaviour
{
    [Tooltip("Punto hacia el que se empuja al jugador (normalmente el centro de la arena).")]
    public Transform centerPoint;

    [Tooltip("Fuerza del empuje hacia el centro.")]
    public float pushForce = 6f;

    private void OnTriggerStay(Collider other)
    {
        // ¿Es el jugador con el script de movimiento?
        PlayerRBController player = other.GetComponent<PlayerRBController>();
        if (player == null || centerPoint == null)
            return;

        // Dirección desde el jugador hacia el centro (solo XZ)
        Vector3 dir = centerPoint.position - player.transform.position;
        dir.y = 0f;
        dir = dir.normalized;

        // Empujón usando el sistema de AddPush del jugador
        player.AddPush(dir * pushForce);
    }
}