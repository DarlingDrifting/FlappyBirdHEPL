using UnityEngine;

public class GameOverScript : MonoBehaviour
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

}
