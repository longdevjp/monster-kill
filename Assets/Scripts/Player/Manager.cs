using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class Manager : MonoBehaviour
{
    public int Coins;
    public TMP_Text CoinsText;
    public int LeftJoy;
    public int RightJoy;
    public Enemy enemy;
    //level
    public int Level;
    public TMP_Text LevelText;
    public float LevelVolume;
    public Slider LevelSlider;
    public Animator LevelUp_Particle;
    public List<GameObject> Enemies; // Danh sách quái vật


    void Start(){
        PlayerPrefs.DeleteKey("Coins"); // Xóa dữ liệu Coins cũ, chỉ giữ lại dòng này khi cần reset
        if (!PlayerPrefs.HasKey("Coins")) {
            PlayerPrefs.SetInt("Coins", 9999);
        }
        Coins = PlayerPrefs.GetInt("Coins");
        CoinsText.text = Coins.ToString();

        Level = PlayerPrefs.GetInt("Level");

        if(Level == 0){
            Level = 1;
            PlayerPrefs.SetInt("Level",Level);
        }

        LevelText.text = Level.ToString();
        LevelVolume = PlayerPrefs.GetFloat("LevelVolume");
        LevelSlider.value = LevelVolume/Level;

        Application.targetFrameRate = 60;
        InvokeRepeating("MakeEnemy", 1, 0);
        // Khởi chạy tạo quái lần đầu tiên
    if (Enemies.Count > 0)
    {
        float initialSpawnTime = Random.Range(1f, 3f);
        Invoke("MakeEnemy", initialSpawnTime);
    }
    }

    public void Down_LeftJoy(){
        LeftJoy = 1;
    }
    public void Up_LeftJoy(){
        LeftJoy = 0;
    }
    public void Down_Right(){
        RightJoy = 1;
    }
    public void Up_RightJoy(){
        RightJoy = 0;
    }

    public GameObject Enemy_1;
    public GameObject Enemy_2;
    public GameObject Enemy_3;

    public void MakeEnemy()
{
    if (Enemies.Count == 0) return; // Kiểm tra nếu danh sách quái rỗng

    // Chọn ngẫu nhiên loại quái vật và tạo
    int index = Random.Range(0, Enemies.Count); 
    GameObject enemy = Instantiate(
        Enemies[index],
        new Vector3(Random.Range(-9, 9), Random.Range(-3.5f, 3.5f)),
        Quaternion.identity
    );

    // Đặt thời gian ngẫu nhiên cho lần tạo quái kế tiếp
    float nextSpawnTime = Random.Range(2f, 7f);
    Invoke("MakeEnemy", nextSpawnTime); // Tạo quái tiếp theo sau khoảng thời gian ngẫu nhiên
}

    // coin  manager 
    public void AddCoins(int num){
        Coins += num;
        PlayerPrefs.SetInt("Coins",Coins);
        CoinsText.text = Coins.ToString();
    }
    public void GetLevel(float num){
        LevelVolume += 0.8f / Level;
        LevelSlider.value = LevelVolume;

        if(LevelVolume >=1){
            LevelVolume = 0;
            LevelSlider.value = 0;
            Level += 1;
            if (LevelUp_Particle != null)
            {
                LevelUp_Particle.SetTrigger("level");
            }
        }
        PlayerPrefs.SetInt("Level",Level);
        LevelText.text = Level.ToString();
        PlayerPrefs.SetFloat("LevelVolume",LevelVolume);
    }
}
