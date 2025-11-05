using UnityEngine;
using UnityEngine.SceneManagement;

public class Button : MonoBehaviour
{
    public void OpenSettings()
    {
        SceneManager.LoadScene("Settings");
    }

    public void OpenTitle()
    {
        SceneManager.LoadScene("Title");
    }

    public void OpenGame()
    {
        SceneManager.LoadScene("GameModeSelect");
    }
}
