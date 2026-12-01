using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Spawner : MonoBehaviour
{
    [Header("Spawn Settings")]
    public GameObject[] obstacles; // Prefabs de obst�culos
    public GameObject coinPrefab; // Prefab de moneda
    public Transform[] spawnPoints; // Lista de puntos de spawn
    public float spawnInterval = 2f; // Tiempo entre cada spawn
    public float coinChance = 0.3f; // Probabilidad de generar una moneda

    private Transform lastSpawnPoint; // �ltimo punto de spawn usado

    void Start()
    {
        InvokeRepeating("SpawnObstacle", 1f, spawnInterval);
    }

    void SpawnObstacle()
    {
        if (spawnPoints.Length == 0)
        {
            return;
        }

        int spawnPointIndex = Random.Range(0, spawnPoints.Length);

        // El bucle anterior se trababa con un solo punto porque exigía elegir uno distinto.
        if (spawnPoints.Length > 1 && spawnPoints[spawnPointIndex] == lastSpawnPoint)
        {
            spawnPointIndex = (spawnPointIndex + 1) % spawnPoints.Length;
        }

        Transform selectedSpawnPoint = spawnPoints[spawnPointIndex];
        lastSpawnPoint = selectedSpawnPoint;

        // Instanciar un obst�culo aleatorio
        int index = Random.Range(0, obstacles.Length);
        GameObject obstacle = obstacles[index];
        Vector3 spawnPosition = selectedSpawnPoint.position;

        if (obstacle.TryGetComponent<ObstaculosMovimiento>(out var movement) && movement.useFixedSpawnHeight)
        {
            spawnPosition.y = movement.spawnHeight;
        }

        Instantiate(obstacle, spawnPosition, Quaternion.identity);

        // Probabilidad de generar una moneda
        if (Random.value < coinChance)
        {
            Vector3 coinPosition = selectedSpawnPoint.position + new Vector3(0, 1.5f, 0);
            Instantiate(coinPrefab, coinPosition, Quaternion.identity);
        }
    }
}
