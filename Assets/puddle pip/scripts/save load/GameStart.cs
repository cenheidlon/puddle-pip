using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using Fungus;

public class GameStart : MonoBehaviour
{
    public Flowchart flowchart;
    public Flowchart settingsFlowchart;
    public Toggle tutorial;
    public Toggle gameSpeed;

    private void Awake()
    {
        string filepath = Application.persistentDataPath.ToString();
        // Debug.Log(Application.persistentDataPath);

        // build the config
        var config = new FBPPConfig()
        {
            SaveFileName = "PlayerPrefs.txt",
            AutoSaveData = false,
            ScrambleSaveData = false,
            EncryptionSecret = "mango",
        };
        
        // pass it to FBPP
        FBPP.Start(config);
    }

    void Start()
    {
        if (FBPP.HasKey("_tutorial") && FBPP.GetInt("_tutorial") == 0)
        {
            if (flowchart.GetBooleanVariable("onMain"))
                    { tutorial.isOn = false; }
            else    { flowchart.SetBooleanVariable("tutorial1", false); }
        }

        if (FBPP.HasKey("_gameFast") && FBPP.GetInt("_gameFast") == 1)
        {
            gameSpeed.isOn = true;
            settingsFlowchart.SetBooleanVariable("gameFast", true);
            settingsFlowchart.ExecuteBlock("toggle/speed");
        }
    }
}