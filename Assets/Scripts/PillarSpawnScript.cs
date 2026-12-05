using UnityEngine;

public class PillarSpawnScript : MonoBehaviour
{

    private float timer = 2.0f;
    public float spawnTime = 2.0f;
    public GameObject Pillars;

    void Update()
    {
        timer += Time.deltaTime;
        if (timer > spawnTime)
        {
            SpawnPillar();
            timer = 0.0f;
        }
    }

    private void SpawnPillar()
    {
        Pillars = Instantiate(Pillars, transform.position, transform.rotation);
    }
}
