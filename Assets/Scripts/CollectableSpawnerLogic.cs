using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CollectableSpawnerLogic : MonoBehaviour
{
    public GameObject collectable;
    public GameObject badCollectable;

    public float collectableSpawnTime = 1.0f;
    public float badCollectableSpawnTime = 2.0f;

    float maxX = 17.5f;
    float maxY = 9.0f;


    // Start is called before the first frame update
    void Start()
    {
        StartCoroutine(spawnCollectables());
        StartCoroutine(spawnBadCollectables());
    }

    IEnumerator spawnCollectables()
    {
        while (true)
        {
            spawnOneCollectable();
            yield return new WaitForSeconds(collectableSpawnTime);
        }
    }

    IEnumerator spawnBadCollectables()
    {
        while (true)
        {
            spawnOneBadCollectable();
            yield return new WaitForSeconds(badCollectableSpawnTime);
        }
    }

    void spawnOneCollectable()
    {
        Instantiate(collectable,
            new Vector3(
                Random.Range(-maxX, maxX),
                Random.Range(-maxY, maxY),
                0
            ), Quaternion.identity);
    }

    void spawnOneBadCollectable()
    {
        Instantiate(badCollectable,
            new Vector3(
                Random.Range(-maxX, maxX),
                Random.Range(-maxY, maxY),
                0
            ), Quaternion.identity);
    }
}
