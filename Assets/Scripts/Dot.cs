using UnityEngine;

public class Dot : MonoBehaviour
{
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            GameManager.Instance.AddScore(10);
            Destroy(gameObject);
        }
    }
}
