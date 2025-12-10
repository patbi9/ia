using UnityEngine;

public class WinButton : MonoBehaviour
{
    public WinUI winUI;

    private void OnTriggerEnter(Collider other)
    {
        // ¿Es el jugador?
        PlayerRBController player = other.GetComponent<PlayerRBController>();
        if (player == null) return;

        // Desactivar control del jugador
        player.enabled = false;

        // Mostrar pantalla de victoria
        if (winUI != null)
        {
            winUI.ShowWin();
        }

        Debug.Log("¡Ganaste! 🎉");
    }
}