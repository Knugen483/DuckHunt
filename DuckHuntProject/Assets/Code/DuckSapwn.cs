using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DuckSapwn : MonoBehaviour
{
    [SerializeField] GameObject duck2PreFab;
    [SerializeField] Transform duck2SpawnPositions;
    [SerializeField] float spawnDelay;


    private void Start()
    {
        StartCoroutine(SpawnDuck());
    }


    IEnumerator SpawnDuck()
    {
        yield return new WaitForSeconds(spawnDelay);
        Instantiate(duck2PreFab, duck2SpawnPositions.position, Quaternion.identity);
        StartCoroutine(SpawnDuck());

    }
}
