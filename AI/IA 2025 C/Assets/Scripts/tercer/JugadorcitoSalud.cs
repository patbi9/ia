using UnityEngine;

public class JugadorcitoSalud : MonoBehaviour
{
    [Header("UI de muerte")]
    public DeathUI deathUI;   // Referencia al manejador de la UI de muerte

    private bool isDead = false;

    public void Die()
    {
        if (isDead) return;
        isDead = true;

        Debug.Log("El jugador murió 💀");

        // Desactivar movimiento
        PlayerRBController controller = GetComponent<PlayerRBController>();
        if (controller != null)
        {
            controller.enabled = false;
        }

        // Mostrar UI de muerte
        if (deathUI != null)
        {
            deathUI.Show();
        }
        Destroy(gameObject);
    }
}