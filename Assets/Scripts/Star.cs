using UnityEngine;

public class Star : MonoBehaviour
{
    [Header("Star Settings")]
    public float rotateSpeed = 100f;  
    public float fallSpeed = 2f;      
    public float lifetime = 8f;       

    void Start()
    {
        Destroy(gameObject, lifetime);
    }

    void Update()
    {
        transform.Translate(Vector3.down * fallSpeed * Time.deltaTime, Space.World);
        transform.Rotate(Vector3.forward * rotateSpeed * Time.deltaTime);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            var scoreManager = FindFirstObjectByType<ScoreManager>();
            if (scoreManager != null)
                scoreManager.AddScore(10);

            Destroy(gameObject);
        }
    }
}
