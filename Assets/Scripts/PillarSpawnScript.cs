using UnityEngine;

public class PillarSpawnScript : MonoBehaviour
{

    private float timer = 0.0f;
    public float spawnTime = 2.0f;

    void Update()
    {
        timer += Time.deltaTime;
        if (timer > spawnTime)
        {
            print(timer);
            timer = 0.0f;
        }
    }
}
