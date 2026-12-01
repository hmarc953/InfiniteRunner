using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ObstaculosMovimiento : MonoBehaviour
{
    public float moveSpeed = 5f; // Velocidad de movimiento
    public float destroyXPosition = -10f; // Punto donde el obst�culo se destruye
    public bool useFixedSpawnHeight;
    public float spawnHeight;
    public float verticalAmplitude;
    public float verticalFrequency = 1f;

    private float initialY;
    private float elapsedTime;

    void Start()
    {
        initialY = transform.position.y;
    }

    void Update()
    {
        // Mueve el obst�culo hacia la izquierda
        transform.position += Vector3.left * moveSpeed * Time.deltaTime;

        if (verticalAmplitude > 0f)
        {
            elapsedTime += Time.deltaTime;

            Vector3 position = transform.position;
            position.y = initialY + Mathf.Sin(elapsedTime * verticalFrequency * 2f * Mathf.PI) * verticalAmplitude;
            transform.position = position;
        }

        // Destruye el obst�culo cuando sale de la pantalla
        if (transform.position.x < destroyXPosition)
        {
            Destroy(gameObject);
        }
    }
}