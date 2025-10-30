using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class SpaceshipController : MonoBehaviour
{
    [Header("Movement Settings")]
    public float speed = 6f;

    [Header("Shooting Settings")]
    public GameObject bulletPrefab;
    public Transform firePoint;
    public float fireRate = 0.3f;   
    private float fireCooldown;

    private Rigidbody2D rb;
    private Vector2 moveDir;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        if (firePoint == null)
            Debug.LogWarning("FirePoint chưa được gán trong Inspector!");
        if (bulletPrefab == null)
            Debug.LogWarning("Bullet Prefab chưa được gán trong Inspector!");
    }

    void Update()
    {
        HandleMovementInput();
        AutoFire(); 
    }

    void FixedUpdate()
    {
        rb.linearVelocity = moveDir.normalized * speed;
    }

    private void HandleMovementInput()
    {
        moveDir.x = Input.GetAxisRaw("Horizontal");
        moveDir.y = Input.GetAxisRaw("Vertical");
    }

    private void AutoFire()
    {
        fireCooldown -= Time.deltaTime;

        if (fireCooldown <= 0f)
        {
            Shoot();
            fireCooldown = fireRate;
        }
    }

    private void Shoot()
    {
        if (bulletPrefab && firePoint)
        {
            Instantiate(bulletPrefab, firePoint.position, firePoint.rotation);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Asteroid"))
        {
            var scoreManager = FindFirstObjectByType<ScoreManager>();
            if (scoreManager != null)
                scoreManager.EndGame();
        }
        else if (other.CompareTag("Star"))
        {
            var scoreManager = FindFirstObjectByType<ScoreManager>();
            if (scoreManager != null)
                scoreManager.AddScore(10);

            Destroy(other.gameObject);
        }
    }
}
