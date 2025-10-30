using UnityEngine;

public class Bullet : MonoBehaviour
{
    [Header("Bullet Settings")]
    public float speed = 10f;
    public AudioClip hitSound; 
    private AudioSource audioSource;

    void Start()
    {
        audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.playOnAwake = false;
    }

    void Update()
    {
        
        transform.Translate(Vector2.up * speed * Time.deltaTime);
        if (transform.position.y > 6f)
            Destroy(gameObject);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Asteroid"))
        {
            if (hitSound != null)
                AudioSource.PlayClipAtPoint(hitSound, transform.position);
        }
    }
}
