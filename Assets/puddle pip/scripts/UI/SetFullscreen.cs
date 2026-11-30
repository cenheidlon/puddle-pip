using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Fungus;

public class SetFullscreen : MonoBehaviour
{
    public Flowchart flowchart;

    void Start()
    {
        if (FBPP.HasKey("isFullscreen") && FBPP.GetInt("isFullscreen") == 0 && flowchart.GetBooleanVariable("isFullscreen") == true)
        {
            flowchart.SetBooleanVariable("isFullscreen", true);
            flowchart.ExecuteBlock("toggle/fullscreen");
        }
        else if (FBPP.HasKey("isFullscreen") && FBPP.GetInt("isFullscreen") == 1 && flowchart.GetBooleanVariable("isFullscreen") == false)
        {
            flowchart.SetBooleanVariable("isFullscreen", false);
            flowchart.ExecuteBlock("toggle/fullscreen");
        }    
    }

    void Update()
    {
        if (Screen.fullScreen && FBPP.GetInt("isFullscreen") == 0)
        {
            flowchart.SetBooleanVariable("isFullscreen", true);
            // flowchart.ExecuteBlock("toggle/fullscreen");
        }

        if (!Screen.fullScreen && FBPP.GetInt("isFullscreen") == 1)
        {
            flowchart.SetBooleanVariable("isFullscreen", false);
            // flowchart.ExecuteBlock("toggle/fullscreen");
        }     
    }
}
