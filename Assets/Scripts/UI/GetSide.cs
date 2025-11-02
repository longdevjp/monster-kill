using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Gétide : MonoBehaviour
{
    public Camera mainCam;
    public string Side;

void Start()
{
    float cameraH = mainCam.orthographicSize * 2;
    float cameraW = cameraH * mainCam.aspect;

    if(Side == "Up")
    {
        Vector3 newPos = new Vector3(mainCam.transform.position.x, mainCam.transform.position.y + cameraH/2, 0);
        transform.position = newPos;
    }

    if (Side == "Down")
    {
        Vector3 newPos = new Vector3(mainCam.transform.position.x, mainCam.transform.position.y - cameraH/2,0);
        transform.position = newPos;
    }

    if(Side == "Left")
    {
        Vector3 newPos = new Vector3(mainCam.transform.position.x - cameraW/2, mainCam.transform.position.y,0);
        transform.position = newPos;
    }

    if(Side == "Right")
    {
        Vector3 newPos = new Vector3(mainCam.transform.position.x + cameraW/2, mainCam.transform.position.y, 0);
        transform.position = newPos;
    }
}
}
