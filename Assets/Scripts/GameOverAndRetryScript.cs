using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOverAndRetryScript : MonoBehaviour
{
    public GameObject gameOverUI;

    void Start()
    {
        gameOverUI.SetActive(false);
    }

    public void EndGame()
    {
        gameOverUI.SetActive(true);

    }

    public void RestartGame()
    {
        SceneManager.LoadScene("Game");
    }
}
