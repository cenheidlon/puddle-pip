using UnityEngine;
using System.Collections.Generic;
using UnityEngine.UI;
using Fungus;
using MoreMountains.Feedbacks;

public class RollDice : MonoBehaviour
{
    public Flowchart flowchart;
    public Sprite[] sprites;
    public Sprite[] hover;
    public Sprite[] select;
    public Sprite[] removeSelect;
    public AudioSource rollSFX;
    public int numRolls = 0;
    public int diceCreated = 0;
    public bool red = false;

    public Items items;
    public Abilities abilities;
    public Spells spells;
    public UpdateGameVals gameVals;
    public CheckVals checkVals;
    public UIAnimations animations;

    public void rollDice()
    {
        for (int i=1; i <= 7; i++)
        {
            rollSFX.Play();

            if (flowchart.GetGameObjectVariable("d"+i).activeSelf && flowchart.GetBooleanVariable("d"+i+"Selected"))
            {
                GameObject dieObj = flowchart.GetGameObjectVariable("d"+i);
                dieObj.transform.GetChild(2).GetComponent<MMF_Player>().PlayFeedbacks();
                dieObj.GetComponent<Image>().sprite = sprites[0];
                dieObj.transform.GetChild(0).gameObject.GetComponent<Image>().sprite = sprites[0];

                int newVal = Random.Range(1,7);
                flowchart.SetIntegerVariable("d"+i+"Value", newVal);
                animations.animQ.Add(animations.wait(0f));
                updateDieVisual(i, newVal);
                rollHappened();
                numRolls++;
            }
        }

        if (spells.spellTrigger == "roll")
        { spells.SendMessage(spells.currentSpell); }
    }

    void rollHappened()
    {
        foreach (Item item in items.equipedRoll)
        { items.SendMessage(item.itemFunc); }
    }

    public void updateDieVisual(int dieName, int val)
    {
        animations.animQ.Add(animations.animDie(dieName, val, sprites[val], hover[val], false));

        if (spells.currentSpell == "shrink")
        {
            int altVal = val-1;
            if (altVal >= 0)
            {
                animations.animQ.Add(animations.wait(0f));
                animations.animQ.Add(animations.animDie(dieName, altVal, sprites[altVal], hover[altVal], true));
                flowchart.SetIntegerVariable("d"+dieName+"Value", altVal);
            }
        }

        StartCoroutine(animations.playQueue()); 
    }

    public void addDie(int val)
    {
        int activeDice = flowchart.GetIntegerVariable("activeDice");
        int currentDice = flowchart.GetIntegerVariable("currentDice");
        int newDie = 0;

        if (activeDice == 7)
        {
            //CAHNGE: bonus for > 7 dice
            gameVals.addToScore("newMU", 6);
            return;
        }
        else if (activeDice < currentDice)
        {
            for (int i=1; i <= currentDice; i++)
            {
                if (!flowchart.GetGameObjectVariable("d"+i).activeSelf)
                {
                    newDie = i;
                    break;
                }
            }
        }
        else 
        {
            newDie = activeDice + 1;
        }

        flowchart.SetIntegerVariable("activeDice", activeDice+1);
        flowchart.GetGameObjectVariable("d"+newDie).SetActive(true);

        if (val == -1)
        {
            flowchart.SetBooleanVariable("d"+newDie+"Selected", true);
            rollDice();
            flowchart.ExecuteBlock("check/single");
        }
        else { abilities.mutateDie(newDie, val); }

        diceCreated++;
        dieCreated();
    }

    void dieCreated()
    {
        foreach (Item item in items.equipedAdd)
        { items.SendMessage(item.itemFunc); }
    }

    public void selectDie(int die)
    {
        int dieVal = flowchart.GetIntegerVariable("d"+die+"Value");
        if (flowchart.GetBooleanVariable("removingDie") || red)
        { 
            flowchart.GetGameObjectVariable("d"+die).GetComponent<Image>().sprite = removeSelect[dieVal];
        }
        else 
        {
            flowchart.GetGameObjectVariable("d"+die).GetComponent<Image>().sprite = select[dieVal];
        }
    }

    public void deselectDie(int die)
    {
        int dieVal = flowchart.GetIntegerVariable("d"+die+"Value");
        flowchart.GetGameObjectVariable("d"+die).GetComponent<Image>().sprite = sprites[dieVal]; 
    }

    void Start() { diceCreated = 0; }
}
