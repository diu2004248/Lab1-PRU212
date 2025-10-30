using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class Asteroid : MonoBehaviour
{
    [Header("Movement Settings")]
    public float minSpeed = 1.5f;
    public float maxSpeed = 3f;
    public float horizontalDrift = 0.7f;
    public float rotationSpeed = 40f;

    [Header("Star Spawn")]
    public GameObject starPrefab;

    private Rigidbody2D rb;
    private float rotateDir;
    private Vector2 moveDir;
    private float moveSpeed;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = 0f;
        rb.linearDamping = 0f;
        rb.angularDamping = 0f;

        float driftX = Random.Range(-horizontalDrift, horizontalDrift);
        moveDir = new Vector2(driftX, -1f).normalized;
        moveSpeed = Random.Range(minSpeed, maxSpeed);
        rb.linearVelocity = moveDir * moveSpeed;

        rotateDir = Random.value < 0.5f ? -1f : 1f;
    }

    void FixedUpdate()
    {
        rb.linearVelocity = moveDir * moveSpeed;
        transform.Rotate(Vector3.forward * rotationSpeed * rotateDir * Time.fixedDeltaTime);
        if (transform.position.y < -6f)
            Destroy(gameObject);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Laser"))
        {
            if (starPrefab)
                Instantiate(starPrefab, transform.position, Quaternion.identity);

            Destroy(other.gameObject);
            Destroy(gameObject);
        }
    }
}
