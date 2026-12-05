using UnityEngine;
using TMPro;

public class ScoreScript : MonoBehaviour
{

    private int scoreValue = 0;
    public TextMeshProUGUI scoreText;

    public void AddScore()
    {
        scoreValue++;
        scoreText.text = scoreValue.ToString();
    }
}
