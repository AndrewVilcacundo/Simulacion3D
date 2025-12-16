using UnityEngine;

public class PowerDot : MonoBehaviour
{
    void Update()
    {
        float scale = 1.3f + Mathf.Sin(Time.time * 4f) * 0.3f;
        transform.localScale = Vector3.one * scale;
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            other.GetComponent<PacmanMovement>().ActivatePower();
            GameManager.Instance.AddScore(50);
            Destroy(gameObject);
        }
    }
}
