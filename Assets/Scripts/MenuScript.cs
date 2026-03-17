using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuScript : MonoBehaviour
{
    void onPlayButton()
    {
        SceneManager.LoadScene("GameScene");
    }

    void onScoresButton()
    {
        SceneManager.LoadScene("ScoresScene");
    }

    void onExitButton()
    {
        Application.Quit();
    }
}
