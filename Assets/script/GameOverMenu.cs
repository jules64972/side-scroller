using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOverMenu : MonoBehaviour
{
    public void RestartLevel()
    {
        ResourceCounter.RestoreLevelStart();

        SceneManager.LoadScene("Lvl1");
    }
}