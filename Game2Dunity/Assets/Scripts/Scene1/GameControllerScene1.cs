using UnityEngine;
using UnityEngine.SceneManagement;

public class GameControllerScene1 : MonoBehaviour
{

    public Timer tiempoEscena;
    public ScreenLoaders screenLoader;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        GameManager.Instance.sumaTimeGlobal(tiempoEscena.StopTime);

    }

    public void NextLevel(string escena)
    {
        // Detener timer y leer el tiempo
        if (tiempoEscena != null)
        {
            tiempoEscena.TimerStop();
        }
        float t = (tiempoEscena != null) ? tiempoEscena.StopTime : 0;

        // Sumar al GameManager
        if (GameManager.Instance != null)
        {
            GameManager.Instance.sumaTimeGlobal(t);
        }
        else
        {
            Debug.LogWarning("GameManager.Instance es null. Asegúrate de tener un GameManager en la escena inicial.");
        }

        // Usar el ScreenLoaders que el profe mostró (si está asignado), si no, fallback a SceneManager
        if (screenLoader != null)
        {
            screenLoader.lectorEscena(escena);
        }
        else
        {
            SceneManager.LoadScene(escena);
        }
    }
}
