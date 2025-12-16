using UnityEngine;
using System.Collections;

public class PacmanMovement : MonoBehaviour
{
    public float speed = 5f;
    public bool isPowered = false;

    private Vector3 direction;
    private Rigidbody rb;
    private float baseSpeed;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        baseSpeed = speed;
    }

    void Update()
    {
        // Detecta una sola pulsación y guarda la dirección
        if (Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.UpArrow))
            direction = Vector3.forward;

        if (Input.GetKeyDown(KeyCode.S) || Input.GetKeyDown(KeyCode.DownArrow))
            direction = Vector3.back;

        if (Input.GetKeyDown(KeyCode.A) || Input.GetKeyDown(KeyCode.LeftArrow))
            direction = Vector3.left;

        if (Input.GetKeyDown(KeyCode.D) || Input.GetKeyDown(KeyCode.RightArrow))
            direction = Vector3.right;
    }

    void FixedUpdate()
    {
        rb.velocity = direction * speed;
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Wall"))
        {
            rb.velocity = Vector3.zero;
            direction = Vector3.zero;
        }

        if (collision.gameObject.CompareTag("Ghost"))
        {
            GameManager.Instance.PlayerHit();
        }
    }

    public void ActivatePower()
    {
        StartCoroutine(PowerMode());
    }

    IEnumerator PowerMode()
    {
        isPowered = true;
        speed = baseSpeed * 2f;

        yield return new WaitForSeconds(5f);

        speed = baseSpeed;
        isPowered = false;
    }

    public void ResetPacman(Vector3 startPos)
    {
        rb.velocity = Vector3.zero;
        direction = Vector3.zero;
        transform.position = startPos;
    }
}
