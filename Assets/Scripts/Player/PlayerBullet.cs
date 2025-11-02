using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerBullet : MonoBehaviour
{
    public GameObject destroyParticle; // Hiệu ứng khi viên đạn va chạm
    public int timeDestroy;

    void Start()
    {
        // Viên đạn sẽ tự động biến mất sau khoảng thời gian chỉ định
        Destroy(this.gameObject, timeDestroy);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        // Kiểm tra va chạm với đối tượng có tag "Enemy"
        if (other.gameObject.CompareTag("Enemy"))
        {
            // Tạo hiệu ứng tại vị trí va chạm
            if (destroyParticle != null)
            {
                GameObject particle = Instantiate(destroyParticle, this.transform.position, Quaternion.identity);
                Destroy(particle, 0.5f); // Xóa hiệu ứng sau 0.5 giây
            }

            // Gây sát thương cho Enemy
            Enemy enemy = other.gameObject.GetComponent<Enemy>();
            if (enemy != null)
            {
                enemy.Damage(Random.Range(20, 70));
            }

            // Xóa viên đạn sau khi va chạm
            Destroy(this.gameObject);
        }
    }
}
