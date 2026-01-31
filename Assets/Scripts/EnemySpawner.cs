using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class EnemySpawner : MonoBehaviour
{
    // Start is called before the first frame update
    public GameObject[] enemyPrefab;
    public float spawnInterval = 2f;


    public float spawnY = 3f;


    void Start()
    {
        StartCoroutine(SpawnEnemyRoutine());
    }
    IEnumerator SpawnEnemyRoutine()
    {
        while (true)
        {
            var randomY = UnityEngine.Random.Range(-spawnY, spawnY);
            Vector3 spawnPos = new Vector3(11.25f, randomY, 0f);
            int randomIndex = UnityEngine.Random.Range(0, enemyPrefab.Length);

            Instantiate(enemyPrefab[randomIndex], spawnPos, Quaternion.identity);

            yield return new WaitForSeconds(spawnInterval);
        }
    }
}
