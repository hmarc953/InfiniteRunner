using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Movimiento : MonoBehaviour
{
    [Header("Player Settings")]
    public float jumpForce = 8f; // Fuerza del salto
    public float crouchScale = 0.5f; // Tama�o del jugador al agacharse
    public float crouchDuration = 0.5f; // Duraci�n de la animaci�n de agacharse

    private Rigidbody rb;
    [SerializeField] private GameManager gameManager;
    private Vector3 originalScale;
    private bool isGrounded = true;
    private bool doubleJumpUsed;
    private bool isCrouching = false;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        originalScale = transform.localScale; // Guarda el tama�o original
    }

    void Update()
    {
        // Saltar
        if (Input.GetKeyDown(KeyCode.Space))
        {
            if (isGrounded)
            {
                rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
                isGrounded = false;
            }
            else if (!doubleJumpUsed)
            {
                Vector3 velocity = rb.linearVelocity;
                velocity.y = 0f;
                rb.linearVelocity = velocity;

                rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
                doubleJumpUsed = true;
            }
        }

        // Agacharse
        if (Input.GetKeyDown(KeyCode.LeftControl) && !isCrouching)
        {
            StartCoroutine(Crouch());
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = true;
            doubleJumpUsed = false;
        }
    }


    private void OnTriggerEnter(Collider other)
    {
        if (GameManager.gameOver || !other.CompareTag("Moneda"))
        {
            return;
        }

        // Antes la moneda atravesaba al jugador sin registrarse como recogida.
        other.enabled = false;
        gameManager.totalCoins++;
        Destroy(other.gameObject);
    }

    // Corrutina para agacharse y volver a su tama�o normal
    private System.Collections.IEnumerator Crouch()
    {
        isCrouching = true;

        Vector3 capsuleExtents = GetComponent<CapsuleCollider>().bounds.extents;
        float crouchedHalfHeight = Mathf.Max(capsuleExtents.y * crouchScale, capsuleExtents.x);
        Vector3 heightOffset = Vector3.up * (capsuleExtents.y - crouchedHalfHeight);

        // Compensa el cambio de altura para que los pies queden en la misma posición.
        transform.localScale = new Vector3(originalScale.x, originalScale.y * crouchScale, originalScale.z);
        rb.position -= heightOffset;

        yield return new WaitForSeconds(crouchDuration);

        rb.position += heightOffset;
        transform.localScale = originalScale;
        isCrouching = false;
    }
}