using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
// using System.Linq;
using TMPro;
using Fungus;
using MoreMountains.Feedbacks;

public class Spells : MonoBehaviour
{
    public Flowchart flowchart;
    public Flowchart endTurnFlowchart;
    public Flowchart abilityFlowchart;

    public Abilities abilities;
    public VolumeControl volume;

    public Sprite[] spellImgs;
    public MMF_Player player;
    public AudioSource bossMusic;
    public AudioSource music;
    // public List<string> spellList;
    public string currentSpell;
    public string spellTrigger;

    int numSpells;
    string[] spellImgNames;
    string spellName;
    string spellDescription;
    List<string> allSpells; // split by act later
    List<string> oneSpells;
    List<string> twoSpells;
    List<string> threeSpells;

    
    void medusa()
    {
        flowchart.ExecuteBlock("set/dice locks"); // turns them all off

        int numDice = flowchart.GetIntegerVariable("currentDice");
        int lockedDie = Random.Range(1, numDice+1);
        flowchart.SetIntegerVariable("lockedDie", lockedDie);
    }

    public void lockDie(int die)
    {
        // int lockedDie = flowchart.GetIntegerVariable("lockedDie");
        GameObject dieObj = flowchart.GetGameObjectVariable("d"+die);
        dieObj.transform.GetChild(5).gameObject.SetActive(true);

        if (currentSpell == "medusa")
        {
            player.PlayFeedbacks();
        }
    }

    
    void blackHole()
    {
        int currentDice = flowchart.GetIntegerVariable("currentDice");
        flowchart.SetIntegerVariable("currentDice", currentDice-1);
        player.PlayFeedbacks();
    }

    
    void vampire() 
    {
        int highestVal = 1;
        int highestDie = 1;

        for (int i=1; i <= 7; i++)
        {
            if (flowchart.GetGameObjectVariable("d"+i).activeSelf)
            {
                int val = flowchart.GetIntegerVariable("d"+i+"Value");
                if ( val > highestVal) { highestVal = val; highestDie = i; } 
            }
        }

        abilities.mutateDie(highestDie, 1);
        player.PlayFeedbacks();
        flowchart.ExecuteBlock("check/all high low");
        // Debug.Log("highest die: "+highestDie);
    }
    
    
    void frozen() 
    { 
        int lockedAb = Random.Range(1, 4);
        flowchart.SetIntegerVariable("lockedAbility", lockedAb);
        abilityFlowchart.GetGameObjectVariable("ab"+lockedAb).transform.GetChild(2).gameObject.SetActive(true);
        player.PlayFeedbacks();
    }




    public void chooseSpell()
    {
        flowchart.SetBooleanVariable("bossRound", true);
        volume.FadeOut(music);
        volume.FadeIn(bossMusic);

        GameObject panel = flowchart.GetGameObjectVariable("statPanel");

        // select spell
        // currentSpell = "no2";
        currentSpell = allSpells[Random.Range(0, allSpells.Count)]; //CHANGE
        flowchart.SetStringVariable("boss", currentSpell);
        allSpells.Remove(currentSpell);
        //TO ADD: spell choosing alg

        
        switch(currentSpell)
        {
            case "medusa":
                spellName = "MEDUSA";
                spellDescription = "a random die cannot be selected by abilities each turn";
                spellTrigger = "start"; // (un)select/dn
                break;
            
            case "blackHole":
                spellName = "BLACK HOLE"; 
                spellDescription = "lose a die for the round";
                spellTrigger = "round";
                break;
            
            case "vampire":
                spellName = "VACUUM"; //VAMPIRE
                spellDescription = "when you roll any dice, turn your die with the largest value to 1";
                spellTrigger = "roll";
                break;
            
            case "shrink":
                spellName = "SHRINK RAY"; //SHRINKFLATION
                spellDescription = "-1 to all dice values";
                // updateDieVisual
                break; 
            
            case "frozen":
                spellName = "FREEZE"; //FROZEN
                spellDescription = "a random ability locks each turn";
                spellTrigger = "start"; // unlock/screen 
                break;
            
            case "enshit":
                spellName = "HANGRY"; //ENSHITIFY
                spellDescription = "abilities that require spending one die cost two dice instead";
                // RemoveDie & confirm dice 
                break;
            
            case "no2":
                spellName = "TWINKLE TOES"; //NITROUS OXIDE
                spellDescription = "sheep moves much faster and further";
                // setUpTimeline
                break;
            
            case "cat":
                spellName = "STICKY HOOVES"; //CAT BURGLAR
                spellDescription = "base score & bonus score are halved before total";
                // totalScore
                break;
        }
        //TO ADD: description formatting?

        // set spell name & description
        panel.transform.GetChild(1).gameObject.GetComponent<TMP_Text>().text = spellName;
        panel.transform.GetChild(2).gameObject.GetComponent<TMP_Text>().text = spellDescription;

        // set spell art
        int imgIndex = System.Array.IndexOf(spellImgNames, currentSpell);
        panel.transform.GetChild(0).GetChild(0).gameObject.GetComponent<Image>().sprite = spellImgs[imgIndex];

        endTurnFlowchart.ExecuteBlock("start boss round");
    }

    
    public void doStart()
    { if (spellTrigger == "start") { this.SendMessage(currentSpell); } }

    public void doCheck()
    { if (spellTrigger == "check") { this.SendMessage(currentSpell); } }

    public void resetSpells()
    {
        if (flowchart.GetBooleanVariable("bossRound"))
        {
            volume.FadeOut(bossMusic);
            music.Play();
        }
        currentSpell = ""; 
        spellTrigger = "";
        flowchart.ExecuteBlock("set/dice locks");
        flowchart.SetBooleanVariable("bossRound", false);
        flowchart.SetStringVariable("boss", "");
        flowchart.SetIntegerVariable("lockedDie", 0);
        flowchart.SetIntegerVariable("lockedAbility", 0);
    }

    void Start()
    {
        allSpells = new List<string>() {"medusa", "blackHole", "vampire", "shrink", "frozen", "enshit", "no2", "cat"};

        oneSpells = new List<string>() {"medusa", "blackHole", "frozen"};
        twoSpells = new List<string>() {"vampire", "enshit", "cat"};
        threeSpells = new List<string>() {"shrink", "no2"};

        numSpells = spellImgs.Length;
        spellImgNames = new string[numSpells];
        for (int i=0; i < numSpells; i++)
        { spellImgNames[i] = spellImgs[i].name; }

        resetSpells();
    }
}
