using NUnit.Framework.Internal.Builders;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DuckSapwn : MonoBehaviour
{
    [SerializeField] GameObject duck2PreFab;
    [SerializeField] GameObject Gold_duckPreFab;
    [SerializeField] Transform Gold_duckSpawnPositions;
    [SerializeField] Transform duck2SpawnPositions;
    [SerializeField] float spawnDelay;


    private void Start()
    {
        StartCoroutine(SpawnDuck());
        StartCoroutine(SpawnGold_duck());

    }


    IEnumerator SpawnDuck()
    {
        yield return new WaitForSeconds(spawnDelay);
        Instantiate(duck2PreFab, duck2SpawnPositions.position, Quaternion.identity);
        StartCoroutine(SpawnDuck());

    }

    IEnumerator SpawnGold_duck()
    {
        yield return new WaitForSeconds(spawnDelay * 3);
        Instantiate(Gold_duckPreFab,Gold_duckSpawnPositions.position, Quaternion.identity);
        StartCoroutine (SpawnGold_duck());

    }


}
