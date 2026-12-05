using UnityEngine;

public class PillarSpawnScript : MonoBehaviour
{

    private float timer = 2.0f;
    public float spawnTime = 2.0f;
    public GameObject Pillars;
    public float randomRange = 2.0f;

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
        transform.position = new Vector3(transform.position.x, Random.Range(-randomRange, randomRange), 0.0f);
        Pillars = Instantiate(Pillars, transform.position, transform.rotation);
    }
}
