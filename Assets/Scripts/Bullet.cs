using UnityEngine;

// Viên đạn bay theo hướng được truyền vào, gây sát thương khi chạm Enemy
public class Bullet : MonoBehaviour
{
    [SerializeField] private float speed = 12f;
    [SerializeField] private int damage = 1;
    private Vector2 direction;

    public void Init(Vector2 dir)
    {
        direction = dir;
        Destroy(gameObject, 3f);   // tự hủy sau 3 giây để không tích tụ
    }

    void Update()
    {
        transform.Translate(direction * speed * Time.deltaTime, Space.World);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.TryGetComponent(out Enemy enemy))
        {
            enemy.TakeDamage(damage);
            Destroy(gameObject);
        }
    }
}
