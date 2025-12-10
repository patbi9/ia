using UnityEngine;
using UnityEngine.SceneManagement;

public class DeathUI : MonoBehaviour
{
    [Header("Panel muerte")]
    public GameObject deathPanel;

    void Start()
    {
        // Al inicio de la escena: ocultamos el panel de muerte
        if (deathPanel != null)
            deathPanel.SetActive(false);
    }

    public void Show()
    {
        if (deathPanel != null)
            deathPanel.SetActive(true);
    }

    public void OnRestartButtonPressed()
    {
        Scene current = SceneManager.GetActiveScene();
        SceneManager.LoadScene(current.buildIndex);
    }
}