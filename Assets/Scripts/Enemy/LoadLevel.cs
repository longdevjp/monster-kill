using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LoadLevel : MonoBehaviour
{
    // Start is called before the first frame update
    public string LevelName;
    public void GetLevelName(string name){
        LevelName = name;
    }
    public void DoLoad(){
        Time.timeScale = 1;
        
         if (LevelName == "GamePlay")
        {
            SceneManager.LoadScene("GamePlay");
        }

        if (LevelName == "Menu")
        {
            SceneManager.LoadScene("Menu");
        }
    }
}
