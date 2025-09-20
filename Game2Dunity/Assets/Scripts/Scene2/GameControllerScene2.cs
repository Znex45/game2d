using UnityEngine;
using UnityEngine.SceneManagement;

public class GameControllerScene2 : MonoBehaviour
{
    public Timer tiempoEscena;
    public ScreenLoaders screenLoaders;

    public void Finish(string escena = "")
    {
        if (tiempoEscena != null)
            tiempoEscena.TimerStop();

        float t = (tiempoEscena != null) ? tiempoEscena.StopTime : 0;

        if (GameManager.Instance != null)
            GameManager.Instance.sumaTimeGlobal(t);
        else
            Debug.LogWarning("GameManager.Instance es null.");

        Debug.Log("Tiempo global acumulado: {GameManager.Instance.Globaltime1} segundos");

        if (!string.IsNullOrEmpty(escena))
        {
            if (screenLoaders != null)
                screenLoaders.lectorEscena(escena);
            else
                SceneManager.LoadScene(escena);
        }
    }
}

