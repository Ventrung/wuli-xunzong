using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HouseDoorCon : MonoBehaviour
{
    public GameObject doorToNextScene;

    private void Start()
    {
        doorToNextScene.SetActive(false);
    }

    public void OpenDoorToNextScene()
    {
        doorToNextScene.SetActive(true);
    }
}
