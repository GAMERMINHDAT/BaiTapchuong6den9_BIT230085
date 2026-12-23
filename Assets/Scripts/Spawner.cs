using UnityEngine;

// Sinh Enemy ngẫu nhiên từ mảng prefab, tại vị trí phía trên màn hình
public class Spawner : MonoBehaviour
{
    [SerializeField] private GameObject[] enemyPrefabs;   // kéo Enemy và EnemyFast vào đây
    [SerializeField] private float interval = 1.5f;
    [SerializeField] private float xRange = 8f;
    [SerializeField] private float spawnY = 6f;

    private float timer;

    void Update()
    {
        timer += Time.deltaTime;
        if (timer >= interval && enemyPrefabs.Length > 0)
        {
            timer = 0f;
            int index = Random.Range(0, enemyPrefabs.Length);
            Vector2 pos = new Vector2(Random.Range(-xRange, xRange), spawnY);
            Instantiate(enemyPrefabs[index], pos, Quaternion.identity);
        }
    }
}
