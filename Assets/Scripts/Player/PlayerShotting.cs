using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR;

public class PlayerShotting : MonoBehaviour
{
    public Joystick joystick; // Joystick để di chuyển và nhắm
    public Rigidbody2D rb; // Biến để truy cập Rigidbody2D của đối tượng
    public Transform Sign; // Điểm nhắm
    public Transform Hand; // Tay của nhân vật
    public GameObject Bullet; // Đạn
    public Transform Tip; // Nơi đạn được bắn ra
    public Transform Tip2; // Nơi đạn được bắn ra
    public Manager Manager; // Quản lý trạng thái joystick

    public float fireRate = 0.2f; // Tốc độ bắn đạn, 0.2 giây
    private float nextFireTime = 0f;
    
    void FixedUpdate()
    {
        // Di chuyển Sign dựa trên joystick (giữ nguyên như cũ)
        Vector2 input = new Vector2(joystick.Horizontal, joystick.Vertical);
        Vector2 newPosition = ((Vector2)Sign.position + input * 30 * Time.deltaTime);
        newPosition.x = Mathf.Clamp(newPosition.x, -10, 10);
        newPosition.y = Mathf.Clamp(newPosition.y, -5, 5);
        rb.MovePosition(newPosition);

        // Xoay Hand theo vị trí của Sign (giữ nguyên như cũ)
        Vector3 relative = Hand.InverseTransformPoint(Sign.position);
        float angle = Mathf.Atan2(relative.y, relative.x) * Mathf.Rad2Deg;
        Hand.Rotate(0, 0, angle);

        // Kiểm tra nếu RightJoy được kéo và bắn đạn
        if (Manager.RightJoy == 1 && Time.time > nextFireTime)
        {
            Shooting(); // Gọi hàm bắn đạn
            nextFireTime = Time.time + fireRate; // Đặt thời gian cho phát bắn tiếp theo
        }
    }

    //public void StartShotting()
    //{
    //    //Điều kiện để bắt đầu bắn khi sử dụng joystick phải
    //    if (Manager.RightJoy == 1)
    //    {
    //        GetComponent<Animator>().SetInteger("Mode", 2);
    //    }
    //}

    //public void EndShotting()
    //{
    //    //// Điều kiện để dừng bắn khi joystick phải không còn input
    //    if (Manager.RightJoy == 0)
    //    {
    //        GetComponent<Animator>().SetInteger("Mode", 0);
    //    }
    //}
    public void StartShotting()
    {
        if (Manager.LeftJoy == 0)
            GetComponent<Animator>().SetInteger("Mode", 2);
        if (Manager.RightJoy == 1)
            GetComponent<Animator>().SetInteger("Mode", 3);
    }

    public void EndShotting()
    {
        if (Manager.LeftJoy == 0)
            GetComponent<Animator>().SetInteger("Mode", 0);
        if (Manager.RightJoy == 1)
            GetComponent<Animator>().SetInteger("Mode", 1);
    }
    public bool AngryMode;
    public void Shooting()
    {
        //if(AngryMode == false){
            // Hàm bắn đạn
            GameObject bullet = Instantiate(Bullet, Tip.position, Quaternion.identity);
            Vector2 direction = (Sign.position - Tip.position).normalized;
            bullet.GetComponent<Rigidbody2D>().velocity = direction * 30;
        //}
        //    else{
        //        // Hàm bắn đạn
        //        GameObject bullet = Instantiate(Bullet, Tip.position, Quaternion.identity);
        //        Vector2 direction = (Sign.position - Tip.position).normalized;
        //        bullet.GetComponent<Rigidbody2D>().velocity = direction * 30;

        //        // Hàm bắn đạn
        //    GameObject bullet2 = Instantiate(Bullet, Tip2.position, Quaternion.identity);
        //    Vector2 direction2 = (Sign.position - Tip2.position).normalized;
        //    bullet2.GetComponent<Rigidbody2D>().velocity = direction * 30;
        //    }
    }
}

