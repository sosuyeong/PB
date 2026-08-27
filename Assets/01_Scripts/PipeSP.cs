using System;
using System.Collections;
using UnityEngine;

public class PipeSP : MonoBehaviour
{
    public GameObject PipePrefab;
    public float spawnRate;
    public float heightRange;

    private void Start()
    {
        StartCoroutine(routine: SpawnPipeRepeat());
    }

    private IEnumerator SpawnPipeRepeat()
    {
        yield return null;

        while (true)
        {
            float randomPositionY = UnityEngine.Random.Range(-heightRange, heightRange);
            Vector3 spawnPosition = new Vector3(transform.position.x, randomPositionY, transform.position.z);
            Instantiate(PipePrefab, spawnPosition, Quaternion.identity);
            yield return new WaitForSeconds(spawnRate);
        }
    }
}
