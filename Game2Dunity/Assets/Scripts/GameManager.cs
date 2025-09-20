using Unity.VisualScripting;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    private float Globaltime = 0;

    

    // Start is called once before the first execution of Update after the MonoBehaviour is created

    private void Awake ()

    {   if (Instance != null && Instance ) 
        {
            Destroy(gameObject);
            return;
        } 
        Instance = this;
        DontDestroyOnLoad(gameObject);

    }
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }


    public void sumaTimeGlobal (float timeScene)
    {
        Globaltime += timeScene;
        Debug.Log($"GameManager: se agregó {timeScene} seg — Globaltime ahora = {Globaltime} seg");
    }
    public float Globaltime1 { get => Globaltime; set => Globaltime = value; }
}
