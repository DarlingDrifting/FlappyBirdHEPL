using UnityEngine;

public class TriggerScore : MonoBehaviour
{

    private ScoreScript scoreScript;

    void Start()
    {
        scoreScript = GameObject.FindAnyObjectByType<ScoreScript>();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        scoreScript.AddScore();
    }

}
