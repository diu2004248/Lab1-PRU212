using UnityEngine;

public class AsteroidSpawner : MonoBehaviour
{
    [Header("Spawner Settings")]
    [Tooltip("Danh sách các prefab asteroid có thể spawn")]
    public GameObject[] asteroidPrefabs;       // Mảng prefab asteroid

    [Tooltip("Tốc độ spawn (giây giữa mỗi lần spawn)")]
    public float spawnRate = 1.5f;

    [Tooltip("Khoảng cách ngang mà asteroid có thể spawn")]
    public float spawnRangeX = 5f;

    [Tooltip("Vị trí Y cố định khi spawn asteroid")]
    public float spawnY = 3f;

    private Vector3 lastSpawnPos;              // Lưu vị trí spawn cuối
    private float minSpawnDistance = 1.5f;     // Khoảng cách tối thiểu giữa các asteroid

    private void Start()
    {
        // Kiểm tra prefab trước khi bắt đầu
        if (asteroidPrefabs == null || asteroidPrefabs.Length == 0)
        {
            Debug.LogError("Không có prefab asteroid nào được gán trong AsteroidSpawner!");
            enabled = false; // Dừng script nếu chưa gán
            return;
        }

        // Bắt đầu spawn liên tục
        InvokeRepeating(nameof(SpawnAsteroid), 1f, spawnRate);
    }

    private void SpawnAsteroid()
    {
        // Lọc ra các prefab hợp lệ (không null)
        GameObject[] validAsteroids = System.Array.FindAll(asteroidPrefabs, a => a != null);

        if (validAsteroids.Length == 0)
        {
            Debug.LogWarning("Tất cả prefab trong danh sách asteroidPrefabs đều null!");
            return;
        }

        // Chọn prefab ngẫu nhiên
        GameObject selectedAsteroid = validAsteroids[Random.Range(0, validAsteroids.Length)];

        // Tạo vị trí spawn ngẫu nhiên (tránh trùng vị trí trước đó)
        Vector3 spawnPos;
        int attempts = 0;
        do
        {
            spawnPos = new Vector3(Random.Range(-spawnRangeX, spawnRangeX), spawnY, 0f);
            attempts++;
        } while (Vector3.Distance(spawnPos, lastSpawnPos) < minSpawnDistance && attempts < 10);

        lastSpawnPos = spawnPos;

        // Tạo asteroid
        GameObject asteroidObj = Instantiate(selectedAsteroid, spawnPos, Quaternion.identity);
        Debug.Log($"🪨 Spawned asteroid: {asteroidObj.name} tại vị trí {spawnPos}");
    }
}