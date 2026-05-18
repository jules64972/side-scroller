using UnityEngine;
using TMPro;

public class FPSCounter : MonoBehaviour
{
    public static FPSCounter instance;

    public TextMeshProUGUI fpsText;

    private bool showFPS = true;

    void Awake()
    {
        // Singleton
        if (instance == null)
        {
            instance = this;

            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Update()
    {
        if (showFPS)
        {
            float fps = 1f / Time.deltaTime;

            fpsText.text = "FPS : " + Mathf.Round(fps);
        }
    }

    public void ToggleFPS()
    {
        showFPS = !showFPS;

        fpsText.gameObject.SetActive(showFPS);
    }
}