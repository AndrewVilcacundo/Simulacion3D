using UnityEngine;

public class GhostMovement : MonoBehaviour
{
    public float speed = 3.75f;
    private Vector3 direction;
    private Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        ChooseDirection();
    }

    void FixedUpdate()
    {
        rb.velocity = direction * speed;
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Wall"))
        {
            ChooseDirection();
        }

        if (collision.gameObject.CompareTag("Player"))
        {
            GameManager.Instance.PlayerHit();
        }
    }

    void ChooseDirection()
    {
        Vector3[] dirs = {
            Vector3.forward,
            Vector3.back,
            Vector3.left,
            Vector3.right
        };

        direction = dirs[Random.Range(0, dirs.Length)];
    }

    public void ResetGhost(Vector3 startPos)
    {
        rb.velocity = Vector3.zero;
        transform.position = startPos;
        ChooseDirection();
    }
}
