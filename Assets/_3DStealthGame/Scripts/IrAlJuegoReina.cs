using UnityEngine;
using UnityEngine.SceneManagement;

public class IrAlJuegoReina : MonoBehaviour
{
    [SerializeField] private string nombreEscena = "Guardianes_reina";

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(nombreEscena);
        }
    }
}