using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Lớp PlayerMovement kế thừa từ MonoBehaviour
public class PlayerMovement : MonoBehaviour
{
    public Joystick joystick; // cái cục tròn xoay xoay
    public Rigidbody2D rb; // Biến để truy cập Rigidbody2D của đối tượng

    public Manager Manager;

    void Start()
    {
        // Hàm Start được gọi một lần khi đối tượng khởi tạo
        // Có thể sử dụng để khởi tạo biến hoặc thiết lập ban đầu
    }

    void FixedUpdate()
    {
        // Lấy input từ joystick, chỉ lấy trục ngang
        Vector2 Input = new Vector2(joystick.Horizontal, 0); // Nhận giá trị từ joystick
        rb.velocity = new Vector2(joystick.Horizontal * 500 * Time.deltaTime, this.rb.velocity.y);
        if(Input.x > 0){
            transform.rotation = Quaternion.Euler(0,0,0);
            GetComponent<Animator>().SetInteger("Mode", 1);
        }
        else if(Input.x < 0){
            transform.rotation = Quaternion.Euler(0,180,0);
            GetComponent<Animator>().SetInteger("Mode", 1);
        }else{
            GetComponent<Animator>().SetInteger("Mode", 0);
        }
        // Di chuyển đối tượng dựa trên input, tốc độ là 10 đơn vị/giây
        rb.velocity = new Vector2(joystick.Horizontal * 500 * Time.deltaTime, this.rb.velocity.y);

        // Kiểm tra hướng di chuyển của người chơi
        if (Input.x > 0) // Kiểm tra nếu di chuyển sang phải
        {
            transform.rotation = Quaternion.Euler(0, 0, 0); // Quay đối tượng về phía phải
            if (Manager.RightJoy == 0)
                GetComponent<Animator>().SetInteger("Mode", 1); // Đặt chế độ hoạt ảnh thành 1 (di chuyển)
            if (Manager.RightJoy == 1)
                GetComponent<Animator>().SetInteger("Mode", 2); // Đặt chế độ hoạt ảnh thành 1 (di chuyển)
        }
        else if (Input.x < 0) // Kiểm tra nếu di chuyển sang trái
        {
            transform.rotation = Quaternion.Euler(0, 180, 0); // Quay đối tượng về phía trái
            if (Manager.RightJoy == 0)
                GetComponent<Animator>().SetInteger("Mode", 1); // Đặt chế độ hoạt ảnh thành 1 (di chuyển)
            if (Manager.RightJoy == 1)
                GetComponent<Animator>().SetInteger("Mode", 2); // Đặt chế độ hoạt ảnh thành 1 (di chuyển)
        }
        else // Nếu không di chuyển
        {
            GetComponent<Animator>().SetInteger("Mode", 0); // Đặt chế độ hoạt ảnh thành 0 (dừng)
        }
    }

    public void Jump(){
        rb.velocity = new Vector2(0,60);
    }
}