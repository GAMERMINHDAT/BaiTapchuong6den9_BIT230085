using UnityEngine;

// Điều khiển Player: di chuyển WASD, bắn bằng chuột trái, cập nhật Animator
[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(Animator))]
public class PlayerController : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float fireRate = 0.25f;   // giây giữa hai viên đạn
    [SerializeField] private GameObject bulletPrefab;  // kéo prefab Bullet vào đây
    [SerializeField] private Transform firePoint;      // object con đặt ở nòng súng

    private Rigidbody2D rb;
    private Animator anim;
    private Vector2 moveInput;
    private float nextShotTime;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
    }

    void Update()
    {
        moveInput = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical")).normalized;
        anim.SetFloat("Speed", moveInput.magnitude);

        if (Input.GetMouseButton(0) && Time.time >= nextShotTime)
        {
            nextShotTime = Time.time + fireRate;
            Shoot();
        }
    }

    void FixedUpdate()
    {
        rb.linearVelocity = moveInput * moveSpeed;   // Unity 6; bản cũ dùng rb.velocity
    }

    void Shoot()
    {
        Vector2 mouseWorld = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        Vector2 dir = (mouseWorld - (Vector2)firePoint.position).normalized;

        // Instantiate prefab viên đạn tại firePoint rồi truyền hướng bắn
        GameObject bullet = Instantiate(bulletPrefab, firePoint.position, Quaternion.identity);
        bullet.GetComponent<Bullet>().Init(dir);
    }
}
