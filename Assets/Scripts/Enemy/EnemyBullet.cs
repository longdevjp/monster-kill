using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyBullet : MonoBehaviour
{
    public GameObject destroyParticle; // Hiệu ứng khi viên đạn va chạm
    public int timeDestroy;
    void Start()
    {
        // Viên đạn sẽ tự động biến mất sau 1 giây
        Destroy(this.gameObject, timeDestroy);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        // Khi đạn va chạm với một vật thể bất kỳ
        if (destroyParticle != null)
        {
            // Tạo hiệu ứng tại vị trí va chạm
            GameObject particle = Instantiate(destroyParticle, this.transform.position, Quaternion.identity);
            Destroy(particle, 0.5f); // Xóa hiệu ứng sau 1 giây
        }
         if(other.gameObject.tag == "Player"){
            other.gameObject.GetComponent<PlayerHealth>().TakeDamage(10);
        }
        
        // Xóa viên đạn ngay lập tức khi có va chạm
        Destroy(this.gameObject);
    }
}
