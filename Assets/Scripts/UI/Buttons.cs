using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Buttons : MonoBehaviour
{
    public void Pause(){
        Time.timeScale = 0;
    }
    public void Play(){
        Time.timeScale = 1;
    }
    public void ResetGame(){
        // load game
    }
    public void QuitGamePlay(){
        //quit game play
    }
    public void ReloadGame()
    {
        Time.timeScale = 1;
        string currentSceneName = SceneManager.GetActiveScene().name;
        SceneManager.LoadScene(currentSceneName);
    }

    // Hàm thoát ra màn hình chính
    public void GoToMainMenu()
    {
        Time.timeScale = 1;
        SceneManager.LoadScene("Scene2"); // Thay "MainMenu" bằng tên scene chính xác
    }
    public void PlayGame(){
        Time.timeScale = 1;
        SceneManager.LoadScene("Scene3");
    }

}
