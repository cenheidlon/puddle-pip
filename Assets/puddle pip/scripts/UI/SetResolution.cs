using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using Fungus;

public class SetResolution : MonoBehaviour
{
    public TMP_Dropdown dropdown;

    void Start() 
    {
        if (PlayerPrefs.HasKey("screenRes"))
            {
                ChangeResolution(PlayerPrefs.GetInt("screenRes"));
            }
    }

    public void ChangeResolution(int index)
    {
        PlayerPrefs.SetInt("screenRes", index);

        switch(index)
        {
            case 0:
                Screen.SetResolution(2560, 1440, true);
                // Debug.Log("we changed"+index);
                break;
            case 1:
                Screen.SetResolution(2560, 1600, true);
                // Debug.Log("we changed"+index);
                break;
            case 2:
                Screen.SetResolution(2560, 1080, true);
                // Debug.Log("we changed"+index);
                break;
            case 3:
                Screen.SetResolution(1920, 1080, true);
                // Debug.Log("we changed"+index);
                break;
            case 4:
                Screen.SetResolution(1920, 1200, true);
                break;
            case 5:
                Screen.SetResolution(1280, 720, true);
                break;
            case 6:
                Screen.SetResolution(1280, 800, true);
                break;
            case 7:
                Screen.SetResolution(640, 480, true);
                break;
        }
    }
}
