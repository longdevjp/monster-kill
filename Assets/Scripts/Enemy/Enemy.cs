using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Enemy : MonoBehaviour
{
    public Rigidbody2D rb;
    public GameObject Player;
    public Transform GunPivot;
    public GameObject Bullet;
    public Transform Tip;
    public float Heath = 100;
    public Slider slider;
    public RectTransform HealthCanvas;
    // coin enemy
    public GameObject Coin;

    void Start()
    {
        Player = GameObject.Find("Player");
        // Gọi hàm Shooring_Enemy sau 1 giây, và tiếp tục gọi lặp lại sau mỗi 1 giây.
        InvokeRepeating("Shooring_Enemy", 1, 0);
    }

    private void LateUpdate()
    {
        // Giữ cho thanh máu (HealthCanvas) luôn thẳng, không bị xoay cùng với đối tượng kẻ địch.
        HealthCanvas.localRotation = Quaternion.Euler(0, 0, -this.transform.eulerAngles.z);
    }

    void FixedUpdate()
    {
        // Tính toán vị trí tương đối của người chơi so với trục xoay súng (GunPivot).
        Vector3 relative = GunPivot.InverseTransformPoint(Player.transform.position);

        // Tính toán góc giữa kẻ địch và người chơi, sau đó chuyển từ radian sang độ.
        float angle = Mathf.Atan2(relative.y, relative.x) * Mathf.Rad2Deg;

        // Xoay súng (GunPivot) của kẻ địch để hướng về người chơi.
        GunPivot.Rotate(0, 0, angle);

        // Nếu kẻ địch ở phía bên phải của người chơi, lật trục xoay của súng để hướng về người chơi.
        if (this.transform.position.x - Player.transform.position.x > 0)
        {
            GunPivot.rotation = Quaternion.Euler(0, 180, GunPivot.transform.eulerAngles.z); // Lật súng
        }
        else
        {
            // Nếu kẻ địch ở bên trái người chơi, không lật súng.
            GunPivot.rotation = Quaternion.Euler(0, 0, GunPivot.transform.eulerAngles.z);
        }

        // Tính toán hướng di chuyển của kẻ địch dựa trên vị trí của người chơi (trái hoặc phải).
        float PlayerDirection = Mathf.Sign(Player.transform.position.x - transform.position.x);

        // Di chuyển kẻ địch về phía người chơi với tốc độ cố định (3 đơn vị).
        rb.velocity = new Vector2(PlayerDirection * 1, rb.velocity.y);
    }

    public void Shooring_Enemy()
    {
        // Tạo một viên đạn từ vị trí của nòng súng (Tip) và không xoay.
        GameObject E_bullet = Instantiate(Bullet, Tip.position, Quaternion.identity);

        // Tính toán hướng bắn viên đạn về phía người chơi.
        Vector2 direction = (Player.transform.position - Tip.position).normalized;

        // Gán vận tốc cho viên đạn, bắn với tốc độ 15 đơn vị.
        E_bullet.GetComponent<Rigidbody2D>().velocity = direction * 15;

        CancelInvoke("Shooring_Enemy");
        InvokeRepeating("Shooring_Enemy", Random.Range(1.1f, 3.1f), 0);

    }

    public void Damage(int dmg)
    {
        // Trừ máu của kẻ địch dựa trên giá trị sát thương (dmg).
        Heath -= dmg;

        // Cập nhật thanh máu dựa trên lượng máu còn lại của kẻ địch.
        slider.value = Heath / 100;

        // Nếu máu của kẻ địch bằng hoặc nhỏ hơn 0, tiêu diệt kẻ địch.
        if (Heath <= 0)
        {
            GameObject.Find("MainCamera").GetComponent<Animator>().SetTrigger("Shake");
            GameObject.Find("Manager").GetComponent<Manager>().GetLevel(0.1f);
            int r = Random.Range(1,4);
            if (r==1)
            Instantiate(Coin,this.transform.position,Quaternion.identity);
            print("Die");
            Destroy(this.gameObject); // Xóa kẻ địch khỏi trò chơi
        }
    }

}
