using UnityEngine;

public class WhiteBallPusher : MonoBehaviour
{
    [Tooltip("Punto hacia atras")]
    public Transform backPoint;

    [Tooltip("Fuerza del empuje hacia atrás.")]
    public float pushForce = 12f;

    private void OnTriggerStay(Collider other)
    {
        PlayerRBController player = other.GetComponent<PlayerRBController>();
        if (player == null || backPoint == null)
            return;

        // Dirección desde el jugador hacia el punto de 'atrás' (solo XZ)
        Vector3 dir = backPoint.position - player.transform.position;
        dir.y = 0f;
        dir = dir.normalized;

        player.AddPush(dir * pushForce);
    }
}