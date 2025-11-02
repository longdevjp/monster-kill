using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
public class Menu : MonoBehaviour
{
    // Start is called before the first frame update
        int Coins;
    int Level;
    float LevelVolume;
    public TMP_Text CoinsText;
    public TMP_Text LevelText;
    public Slider LevelSlider;
    void Awake()
    {
        if (!PlayerPrefs.HasKey("Coins")) {
            PlayerPrefs.SetInt("Coins", 9999);
        }
        Coins = PlayerPrefs.GetInt("Coins");
        CoinsText.text = Coins.ToString();

        Level = PlayerPrefs.GetInt("Level");

        if(Level == 0){
            Level = 1;
            PlayerPrefs.SetInt("Level",Level);
            PlayerPrefs.SetInt("Guns0",2);
            PlayerPrefs.SetInt("Hats0",2);
        }

        LevelText.text = Level.ToString();
        LevelVolume = PlayerPrefs.GetFloat("LevelVolume");
        LevelSlider.value = LevelVolume/Level;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
