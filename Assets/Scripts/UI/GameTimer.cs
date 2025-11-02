using System;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class GameTimer : MonoBehaviour
{
    public int SystemTimeLast;
    public TMP_Text LifeTimer_Text;
    public TMP_Text Life_Text;
    public GameObject PlayButton; // Nút chơi game
    private int Life;
    private int Counter;
    private int OfflineCounter;
    private int SystemTime_Now;
    public TMP_Text OutOfLivesText;  // Thêm Text để hiển thị thông báo hết trái tim

    void Start()
    {
        Life = PlayerPrefs.GetInt("Life", 10);
        Life_Text.text = Life.ToString();

        SystemTimeLast = PlayerPrefs.GetInt("SystemTime_Last", 0);
        SystemTime_Now = (DateTime.UtcNow.Month * 2538000) +
                         (DateTime.UtcNow.Day * 84600) +
                         (DateTime.UtcNow.Hour * 3600) +
                         (DateTime.UtcNow.Minute * 60) +
                         DateTime.UtcNow.Second;

        OfflineCounter = SystemTime_Now - SystemTimeLast;

        if (OfflineCounter > 600)
        {
            while (OfflineCounter >= 600)
            {
                OfflineCounter -= 600;
                Life += 1;

                if (Life >= 10)
                {
                    OfflineCounter = 0;
                }
            }

            PlayerPrefs.SetInt("Life", Life);
            Life_Text.text = Life.ToString();
        }

        Counter = 600 - OfflineCounter;
        if (Life < 10)
        {
            InvokeRepeating("Timer", 0, 1);
        }
        else
        {
            LifeTimer_Text.text = "Full";
        }

        SystemTimeLast = SystemTime_Now - OfflineCounter;
        PlayerPrefs.SetInt("SystemTime_Last", SystemTimeLast);

        UpdatePlayButton(); // Cập nhật UI nút Play khi bắt đầu
    }

    TimeSpan timeSpan;

    public void Timer()
    {
        Counter -= 1;

        timeSpan = TimeSpan.FromSeconds(Counter);
        int hours = timeSpan.Hours;
        int minutes = timeSpan.Minutes;
        int seconds = timeSpan.Seconds;

        string timeString = string.Format("{0:00}:{1:00}:{2:00}", hours, minutes, seconds);
        LifeTimer_Text.text = timeString;

        if (Counter <= 1)
        {
            Counter = 600;
            Life += 1;

            if (Life >= 10)
            {
                Counter = 0;
                CancelInvoke("Timer");
                LifeTimer_Text.text = "Full";
            }

            PlayerPrefs.SetInt("Life", Life);
            Life_Text.text = Life.ToString();
        }
    }

    // Hàm được gọi khi người chơi bắt đầu chơi game
    public void UpdatePlayButton()
    {
        if (Life <= 0)
        {
            PlayButton.GetComponent<Button>().interactable = false; // Vô hiệu hóa nút Play
            OutOfLivesText.gameObject.SetActive(true); // Hiển thị thông báo hết trái tim
            OutOfLivesText.text = "Hết trái tim rồi hãy liên hệ longDz :))!"; // Hiển thị thông báo dưới nút
        }
        else
        {
            PlayButton.GetComponent<Button>().interactable = true; // Kích hoạt lại nút Play
            OutOfLivesText.gameObject.SetActive(false); // Ẩn thông báo nếu có trái tim
        }
    }

    public void PlayGame()
    {
        if (Life > 0)
        {
            Life -= 1;
            PlayerPrefs.SetInt("Life", Life);
            Life_Text.text = Life.ToString();
            OutOfLivesText.gameObject.SetActive(false); // Ẩn thông báo nếu có trái tim
        }
        else
        {
            OutOfLivesText.gameObject.SetActive(true); // Hiển thị thông báo "Hết trái tim"
            OutOfLivesText.text = "Hết trái tim rồi hãy liên hệ longDz :))!";
        }

        UpdatePlayButton(); // Cập nhật nút Play khi người chơi nhấn "Play"
    }
}
