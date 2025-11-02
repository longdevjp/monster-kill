using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AngryMode : MonoBehaviour
{
    public GameObject Hand;
    public GameObject AngryPage;
    public void Start(){
        Start_AngryMode();
    }
    public void Start_AngryMode(){
        AngryPage.SetActive(true);
        Hand.SetActive(true);
        GetComponent<Animator>().speed = 2;
        GetComponent<PlayerShotting>().AngryMode = true;

        //PlayMusic

    }
    public void Stop_AngryMode(){
        AngryPage.SetActive(false);
        Hand.SetActive(false);
        GetComponent<Animator>().speed = 1;
        GetComponent<PlayerShotting>().AngryMode = false;

        //PlayMusic
        
    }
}
