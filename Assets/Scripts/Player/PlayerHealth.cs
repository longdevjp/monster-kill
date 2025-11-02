using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PlayerHealth : MonoBehaviour
{
    public float Health = 100;
    public Slider HealthBar;
    // hien cai menu thua cuoc
    public GameObject LosePage;
    public void TakeDamage(int dmg){
        Health -= dmg;
        if(Health >= 100){
            Health = 100;
        }
        HealthBar.value = Health/100;

       if(Health <= 0){
        GetComponent<Animator>().SetInteger("Mode" ,5); 
        // Đảm bảo animation "Die" được kích hoạt trước
        GetComponent<PlayerCollect>().enabled = false;
        GetComponent<PlayerMovement>().enabled = false; 
        LosePage.SetActive(true); // Hiển thị LosePage sau khi animation đã chạy
    }
    }
}
