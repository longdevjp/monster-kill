using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Shop : MonoBehaviour
{
    public int Coins;
    public int[] Guns;
    public GameObject[] Guns_Buy_Btn;
    public GameObject[] Guns_Select_Btn;
    public GameObject[] Guns_Taken_Btn;
    void Start()
    {
        Coins = PlayerPrefs.GetInt("Coins");
        GetData();
    }

    public void GetData(){
         for (int i = 0; i < Guns.Length; i++)
        {
            Guns[i] = PlayerPrefs.GetInt("Guns" + i.ToString());

            if (Guns[i] == 0) //Not Bought
            {
                Guns_Buy_Btn[i].SetActive(true);
                Guns_Select_Btn[i].SetActive(false);
                Guns_Taken_Btn[i].SetActive(false);
            }
            else if (Guns[i] == 1) //Bought
            {
                Guns_Buy_Btn[i].SetActive(false);
                Guns_Select_Btn[i].SetActive(true);
                Guns_Taken_Btn[i].SetActive(false);
            }
            else if (Guns[i] == 2) //Selected
            {
                Guns_Buy_Btn[i].SetActive(false);
                Guns_Select_Btn[i].SetActive(false);
                Guns_Taken_Btn[i].SetActive(true);
            }
        }
    }

    int Gun_Price;
    int Gun_Number;

    public void Price(int pri)
    {
        Gun_Price = pri;
    }

    public void Number(int num)
    {
        Gun_Number = num;
        Buy();
    }

    public void Buy()
    {
        // Code to execute when buying a gun
        if (Coins >= Gun_Price) 
        {
            Coins -= Gun_Price;
            PlayerPrefs.SetInt("Coins", Coins);

            Guns[Gun_Number] = 1;
            PlayerPrefs.SetInt("Guns" + Gun_Number.ToString(), Guns[Gun_Number]); 

            GetData();
        }
    }

    public void Select(int num)
    {
        for (int i = 0; i < Guns.Length; i++)
        {
            if (Guns[i] == 2)
            {
                Guns[i] = 1;
                PlayerPrefs.SetInt("Guns" + i.ToString(), 1);
            }
        }

        Guns[num] = 2;
        PlayerPrefs.SetInt("Guns" + num.ToString(), 2);

        GetData(); 
    }
}
