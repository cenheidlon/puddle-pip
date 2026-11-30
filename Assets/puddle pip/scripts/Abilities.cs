using UnityEngine;
using System.Collections.Generic;
using UnityEngine.UI;
using Fungus;
using MoreMountains.Feedbacks;

public class Abilities : MonoBehaviour
{
    public Flowchart flowchart;
    public Flowchart abilityFlowchart;
    public GameObject instructions; // instruction text when selecting dice
    public GameObject abInstructions; // instructions when selecting ability

    public Colours colours;
    public Spells spells;
    public UpdateGameVals gameVals;
    public RollDice diceControl;
    public CheckOfKind checkKind;
    public DoReroll doReroll;
    public DoDieRemove doRemove;
    public UIAnimations animations;

    public List<Ability> allAbilities;
    public List<Ability> unlockedAbilities;
    // public List<Ability> genAbilities;
    // public List<Ability> rrAbilities;
    // public List<Ability> twoKindAbilities;
    // public List<Ability> moneyAbilities;
    // public List<Ability> spendAbilities;

    public List<Ability> abilitiesEquiped;
    // public List<Ability> abilitiesRR;
    // public List<Ability> abilitiesTwoKind;
    // public List<Ability> abilitiesMoney;
    // public List<Ability> abilitiesSpend;

    Ability rerollOne = new Ability(
        "rerollOne", "Reroll One", 1, 
        new List<string>() {"RR"}, 1, "doRerollOne");
    
    Ability rerollAll = new Ability(
        "rerollAll", "Reroll All", 4, 
        new List<string>() {"RR"}, "doRerollAll");
    
    Ability rerollTwo4One = new Ability(
        "rerollTwo4One", "Reroll Two", 2, 
        new List<string>() {"RR", "spend"}, true, 2, "doRerollTwo4One");
    
    Ability die4NMU = new Ability(
        "die4NMU", "One for Bonus Mult", 2, 
        new List<string>() {"nmu", "spend", "score"}, true, "doDie4NMU");
    
    Ability twoFours = new Ability(
        "twoFours", "Make Two 4s", 2, 
        new List<string>() {"two kind", "nba", "mutate"}, 2, "doTwoFours");
    
    Ability explodingSixes = new Ability(
        "explodingSixes", "Exploding Sixes", 5, 
        new List<string>() {"nba", "RR", "spend"}, true, "doExplodingSixes");
    
    Ability moneyToBBA = new Ability(
        "moneyToBBA", "Money to Base Score", 1, 
        new List<string>() {"$", "bba", "score"}, "doMoneyToBBA");
    
    Ability copyDie = new Ability(
        "copyDie", "Copy Die", 1, 
        new List<string>() {"nmu", "two kind", "mutate"}, 1, "doCopyDie");
    
    Ability reactivateAb = new Ability(
        "reactivateAb", "Reactivate an Ability", 4, 
        new List<string>() {"gen"}, "doReactivateAb");
    
    Ability oneToOneDie = new Ability(
        "oneToOneDie", "Add 1 to One", 1,
        new List<string>() {"nba", "two kind", "mutate"}, 1, "doOneToOneDie");
    
    Ability addOneToBBA = new Ability(
        "addOneToBBA", "Add Die to Base", 1,
        new List<string>() {"bba", "score"}, 1, "doAddOneToBBA");
    
    Ability die4DoubleBBA = new Ability(
        "die4DoubleBBA", "x2 One to Base Score", 2,
        new List<string>() {"bba", "spend", "score"}, true, "doDie4DoubleBBA");
    
    Ability avgMults = new Ability(
        "avgMults", "Average Base and Bonus Mults", 3,
        new List<string>() {"bmu", "nmu", "score"}, "doAvgMults");
    
    Ability oneForAllAddOne = new Ability(
        "oneForAllAddOne", "One for All", 4,
        new List<string>() {"nba", "spend", "mutate"}, true, "doOneForAllAddOne");
   
    Ability splitOne = new Ability(
        "splitOne", "Split One Die", 3,
        new List<string>() {"nba", "two kind", "add"}, 1, "doSplitOne");

    Ability splitOneRand = new Ability(
        "splitOneRand", "Split One Die Randomly", 2,
        new List<string>() {"nba", "two kind", "add"}, 1, "doSplitOneRand");
    
    Ability twoToTwoDice = new Ability(
        "twoToTwoDice", "Add 2 to Two Dice", 4,
        new List<string>() {"nba", "two kind", "mutate"}, 2, "doTwoToTwoDice");
    
    Ability oneForDoubleBBA = new Ability(
        "oneForDoubleBBA", "One for x2 Base Score", 4,
        new List<string>() {"bba", "spend", "score"}, true, "doOneForDoubleBBA");
    
    Ability subOneFromTwo = new Ability(
        "subOneFromTwo", "Minus 1 to Two Dice", 3,
        new List<string>() {"two kind", "spend", "mutate"}, 2, "doSubOneFromTwo");

    Ability plusOneDie = new Ability(
        "plusOneDie", "Add a Die", 2,
        new List<string>() {"spend", "roll", "add"}, "doPlusOneDie");

    Ability dupeADie = new Ability(
        "dupeADie", "Cloning Machine", 1,
        new List<string>() {"add", "nba", "two kind"}, 1, "doDupeADie");

    Ability doubleDieVal = new Ability(
        "doubleDieVal", "Double a Die's Val", 2,
        new List<string>() {"mutate", "nba", "two kind"}, 1, "doDoubleDieVal");

    Ability flipDice = new Ability(
        "flipDice", "Flapjacks", 2,
        new List<string>() {"mutate", "nba"}, "doFlipDice");

    Ability dieToNBAAndRR = new Ability(
        "dieToNBAAndRR", "Add Die to Bonus Score", 2,
        new List<string>() {"RR", "nba"}, 1, "doDieToNBAAndRR");

    // Ability name = new Ability(
    //     "", "", 1,
    //     new List<string>() {}, "do");



    void doRerollOne()
    {
        if (flowchart.GetIntegerVariable("selectedDie") == 0)
        {
            openDiceSelect(rerollOne.dieToSelect, "choose one die to reroll");
        }
        else 
        {
            flowchart.ExecuteBlock("lock/screen");
            diceControl.rollDice();
            recalcDice(rerollOne.dieToSelect);
            doReroll.rerollHappened(rerollOne.dieToSelect);
            closeDiceSelect();
        }   
    }

    void doRerollTwo4One()
    {
        if (flowchart.GetIntegerVariable("selectedDie") == 0)
        {
            openDiceSelect(rerollTwo4One.dieToSelect, "choose two dice to reroll");
        }
        else 
        {
            flowchart.ExecuteBlock("lock/screen");
            diceControl.rollDice();
            recalcDice(rerollTwo4One.dieToSelect);
            doReroll.rerollHappened(rerollTwo4One.dieToSelect);
            closeDiceSelect();
        }
    }

    public void doRerollAll()
    {
        flowchart.ExecuteBlock("lock/screen");
        int numDice = 0;

        for (int i=1; i <= 7; i++)
        {
            if (flowchart.GetGameObjectVariable("d"+i).activeSelf && flowchart.GetIntegerVariable("lockedDie") != i)
            {
                flowchart.SetBooleanVariable("d"+i+"Selected", true);
                numDice++;
            }
        }
        
        diceControl.rollDice();
        recalcDice(numDice);
        doReroll.rerollHappened(numDice);
        closeDiceSelect();
    }

    void doDie4NMU()
    {
        flowchart.ExecuteBlock("lock/screen");
        gameVals.addToScore("newMU", 4); 
        closeDiceSelect();
    }

    
    void doTwoFours()
    {
        if (flowchart.GetIntegerVariable("selectedDie") == 0)
        {
            openDiceSelect(twoFours.dieToSelect, "choose two dice to turn into 4s");
        }
        else
        {
            flowchart.ExecuteBlock("lock/screen");

            for (int i=1; i <= 7; i++)
            {
                if (flowchart.GetGameObjectVariable("d"+i).activeSelf && flowchart.GetBooleanVariable("d"+i+"Selected"))
                { mutateDie(i, 4); }
            }

            flowchart.ExecuteBlock("check/all high low");
            closeDiceSelect();  
        }
    }

    void doExplodingSixes()
    {
        flowchart.ExecuteBlock("lock/screen");
        doRerollAll();

        while (checkForVal(6) > 0)
        {
            int numSixes = checkForVal(6);
            gameVals.addToScore("newBA", (int) 6*numSixes);
            diceControl.rollDice();
            Debug.Log("rerolled "+numSixes+" sixes");
            recalcDice(numSixes);
            doReroll.rerollHappened(numSixes);
        }

        closeDiceSelect();
    }

    void doMoneyToBBA()
    { 
        flowchart.ExecuteBlock("lock/screen");
        gameVals.addToScore("baseBA", flowchart.GetIntegerVariable("money")); 
        closeDiceSelect();
    }

    
    void doCopyDie()
    {
        int currentDie = flowchart.GetIntegerVariable("selectedDie");

        if (currentDie == 0)
        {
            openDiceSelect(copyDie.dieToSelect, "choose die to be copied");
        }
        else if (flowchart.GetIntegerVariable("firstSelected") == 0)
        {
            flowchart.SetIntegerVariable("firstSelected", currentDie);
            flowchart.ExecuteBlock("set/all dice deselected");
            openDiceSelect(copyDie.dieToSelect, "choose die to be overwritten");
        }
        else 
        {
            flowchart.ExecuteBlock("lock/screen");
            int copiedDie = flowchart.GetIntegerVariable("firstSelected");
            int newVal = flowchart.GetIntegerVariable("d"+copiedDie+"Value");
            mutateDie(currentDie, newVal);
            flowchart.ExecuteBlock("check/all high low");
            flowchart.SetIntegerVariable("firstSelected", 0);
            closeDiceSelect();
        }
    }

    void doReactivateAb()
    {
        int abilitySlot = abilityFlowchart.GetIntegerVariable("selectedSlot");

        if (abilitySlot == 0)
        {
            flowchart.ExecuteBlock("lock/screen");
            abilityFlowchart.ExecuteBlock("swap abilities");
            TextAdapter textAdapter = new TextAdapter();
            textAdapter.InitFromGameObject(abInstructions);
            textAdapter.Text = "choose ability to reactivate";

            // need to change this to num abilities if more are added
            for (int i=1; i <= 3; i++)
            {
                GameObject ability = GameObject.Find("abilitiesToSelect/abilitySelect"+i);
                Button abButton = ability.GetComponent<Button>();

                if (!flowchart.GetBooleanVariable("ab"+i))
                // && flowchart.GetIntegerVariable("activeAbility") != i
                {
                    abButton.interactable = true;
                }
                else 
                {
                    abButton.interactable = false;
                }
            }
        }
        else 
        {
            abilityFlowchart.SetIntegerVariable("selectedSlot", 0);
            flowchart.SetBooleanVariable("ab"+abilitySlot, true);
            closeDiceSelect();
        }
    }

    void doOneToOneDie()
    {
        int die = flowchart.GetIntegerVariable("selectedDie");

        if (die == 0)
        {
            openDiceSelect(oneToOneDie.dieToSelect, "choose one die to +1");
        }
        else
        {
            flowchart.ExecuteBlock("lock/screen");
            addToDie(die, 1);
            flowchart.ExecuteBlock("check/all high low");
            flowchart.ExecuteBlock("calc/BA new");
            closeDiceSelect();
        }
    }

    void doAddOneToBBA()
    {
        int die = flowchart.GetIntegerVariable("selectedDie");

        if (die == 0)
        {
            openDiceSelect(addOneToBBA.dieToSelect, "choose one die to add to base score");
        }
        else 
        {
            flowchart.ExecuteBlock("lock/screen");
            gameVals.addToScore("baseBA", flowchart.GetIntegerVariable("d"+die+"Value"));
            closeDiceSelect();
        }
    }

    void doDie4DoubleBBA()
    {
        flowchart.ExecuteBlock("lock/screen");
        int dieVal = flowchart.GetIntegerVariable("removedDieVal");
        gameVals.addToScore("baseBA", (int) dieVal*2);
        closeDiceSelect();
        // int die = flowchart.GetIntegerVariable("selectedDie");

        // if (die == 0)
        // {
        //     openDiceSelect(die4DoubleBBA.dieToSelect, "choose one die to remove");
        //     diceControl.red = true;
        // }
        // else 
        // {
        //     flowchart.ExecuteBlock("lock/screen");
        //     int dieVal = flowchart.GetIntegerVariable("d"+die+"Value");
        //     flowchart.ExecuteBlock("remove die");
        //     gameVals.addToScore("baseBA", (int) dieVal*2);
        //     diceControl.red = false;
        //     closeDiceSelect();
        // }
    }

    void doAvgMults()
    {
        flowchart.ExecuteBlock("lock/screen");

        int bmu = flowchart.GetIntegerVariable("baseMU");
        int nmu = flowchart.GetIntegerVariable("newMU");
        int total = bmu + nmu;

        if (total%2 == 0)
        {
            int avg = (int) total/2;
            gameVals.addToScore("baseMU", avg-bmu);
            gameVals.addToScore("newMU", avg-nmu);
            // flowchart.SetIntegerVariable("baseMU", avg);
            // flowchart.SetIntegerVariable("newMU", avg);
        }
        else 
        {
            total--;
            int avg = (int) total/2;
            int which = Random.Range(1,3);
            if (which == 1) 
            {
                gameVals.addToScore("baseMU", avg-bmu+1);
                gameVals.addToScore("newMU", avg-nmu);
                // flowchart.SetIntegerVariable("baseMU", avg+1);
                // flowchart.SetIntegerVariable("newMU", avg);
            }
            else 
            {
                gameVals.addToScore("baseMU", avg-bmu);
                gameVals.addToScore("newMU", avg-nmu+1);
                // flowchart.SetIntegerVariable("baseMU", avg);
                // flowchart.SetIntegerVariable("newMU", avg+1);
            }
        }

        closeDiceSelect();
    }

    void doOneForAllAddOne()
    {
        flowchart.ExecuteBlock("lock/screen");

        List<int> dice = new List<int>();
        for (int i=1; i <= 7; i++)
        {
            if (flowchart.GetGameObjectVariable("d"+i).activeSelf && flowchart.GetIntegerVariable("lockedDie") != i)
            { dice.Add(i); }
        }

        foreach (int die in dice) { addToDie(die, 1); }

        flowchart.ExecuteBlock("check/all high low");
        flowchart.ExecuteBlock("calc/BA new");
        closeDiceSelect();
    }

    void doSplitOne()
    {
        int die = flowchart.GetIntegerVariable("selectedDie");

        if (die == 0)
        {
            openDiceSelect(splitOne.dieToSelect, "choose one die to split");
        }
        else 
        {
            flowchart.ExecuteBlock("lock/screen");
            int dieVal = flowchart.GetIntegerVariable("d"+die+"Value");
            int newVal = 0;

            if      (dieVal == 1) { diceControl.addDie(1); }
            else if (dieVal == 0) { diceControl.addDie(0); }
            else 
            {
                if (dieVal%2 == 0) { newVal = (int) dieVal/2; }
                else               { newVal = (int) (dieVal-1)/2; }

                mutateDie(die, newVal);

                if (dieVal%2 == 0) { diceControl.addDie(newVal); }
                else               { diceControl.addDie(newVal+1); }
            }

            flowchart.ExecuteBlock("check/all high low");
            flowchart.ExecuteBlock("calc/BA new");
            closeDiceSelect();
        }
    }

    void doSplitOneRand()
    {
        int die = flowchart.GetIntegerVariable("selectedDie");

        if (die == 0)
        {
            openDiceSelect(splitOne.dieToSelect, "choose one die to split");
        }
        else 
        {
            flowchart.ExecuteBlock("lock/screen");
            int dieVal = flowchart.GetIntegerVariable("d"+die+"Value");

            if (dieVal == 0) { diceControl.addDie(0); }
            else
            {
                int val1 = 0;
                int val2 = 0;

                if (dieVal == 1) 
                     { val1 = 1;                       val2 = 0; }
                else if (Random.Range(1, 21) == 1)
                     { val1 = dieVal;                  val2 = 0; }
                else { val1 = Random.Range(1, dieVal); val2 = dieVal-val1; }

                
                
                mutateDie(die, val1);
                diceControl.addDie(val2);
            }

            flowchart.ExecuteBlock("check/all high low");
            flowchart.ExecuteBlock("calc/BA new");
            closeDiceSelect();
        }
    }

    void doTwoToTwoDice()
    {
        if (flowchart.GetIntegerVariable("selectedDie") == 0)
        {
            openDiceSelect(twoToTwoDice.dieToSelect, "choose two dice to +2");
        }
        else
        {
            flowchart.ExecuteBlock("lock/screen");

            for (int i=1; i <= 7; i++)
            {
                if (flowchart.GetGameObjectVariable("d"+i).activeSelf && flowchart.GetBooleanVariable("d"+i+"Selected"))
                { addToDie(i, 2); }
            }
            
            flowchart.ExecuteBlock("check/all high low");
            flowchart.ExecuteBlock("calc/BA new");
            closeDiceSelect();
        }   
    }

    void doOneForDoubleBBA()
    {
        flowchart.ExecuteBlock("lock/screen");
        int bba = flowchart.GetIntegerVariable("baseBA");
        gameVals.addToScore("baseBA", bba);
        closeDiceSelect();
    }

    void doSubOneFromTwo()
    {
        if (flowchart.GetIntegerVariable("selectedDie") == 0)
        {
            openDiceSelect(subOneFromTwo.dieToSelect, "choose two dice to +2");
        }
        else
        {
            flowchart.ExecuteBlock("lock/screen");

            for (int i=1; i <= 7; i++)
            {
                if (flowchart.GetGameObjectVariable("d"+i).activeSelf && flowchart.GetBooleanVariable("d"+i+"Selected"))
                { addToDie(i, -1); }
            }
            
            flowchart.ExecuteBlock("check/all high low");
            flowchart.ExecuteBlock("calc/BA new");
            closeDiceSelect();
        } 
    }

    void doPlusOneDie()
    {
        flowchart.ExecuteBlock("lock/screen");
        diceControl.addDie(-1);
        flowchart.ExecuteBlock("check/all high low");
        flowchart.ExecuteBlock("calc/BA new");
        closeDiceSelect();
    }

    void doDupeADie()
    {
        int die = flowchart.GetIntegerVariable("selectedDie");

        if (die == 0)
        {
            openDiceSelect(dupeADie.dieToSelect, "choose one die to duplicate");
        }
        else
        {
            flowchart.ExecuteBlock("lock/screen");
            diceControl.addDie(flowchart.GetIntegerVariable("d"+die+"Value"));
            flowchart.ExecuteBlock("check/all high low");
            flowchart.ExecuteBlock("calc/BA new");
            closeDiceSelect();
        }
    }

    void doDoubleDieVal()
    {
        int die = flowchart.GetIntegerVariable("selectedDie");

        if (die == 0)
        {
            openDiceSelect(doubleDieVal.dieToSelect, "choose which die will double its value");
        }
        else
        {
            flowchart.ExecuteBlock("lock/screen");
            addToDie(die, flowchart.GetIntegerVariable("d"+die+"Value"));
            flowchart.ExecuteBlock("check/all high low");
            flowchart.ExecuteBlock("calc/BA new");
            closeDiceSelect();
        }
    }

    void doFlipDice()
    {
        flowchart.ExecuteBlock("lock/screen");

        for (int i=1; i <= 7; i++)
        {
            if (flowchart.GetGameObjectVariable("d"+i).activeSelf && flowchart.GetIntegerVariable("lockedDie") != i)
            { mutateDie(i, 7-flowchart.GetIntegerVariable("d"+i+"Value")); }
        }
        flowchart.ExecuteBlock("check/all high low");
        flowchart.ExecuteBlock("calc/BA new");
        closeDiceSelect();
    }

    void doDieToNBAAndRR()
    {
        int die = flowchart.GetIntegerVariable("selectedDie");

        if (die == 0)
        {
            openDiceSelect(dieToNBAAndRR.dieToSelect, "choose one die to add to base score and reroll");
        }
        else 
        {
            flowchart.ExecuteBlock("lock/screen");
            gameVals.addToScore("newBA", flowchart.GetIntegerVariable("d"+die+"Value"));
            diceControl.rollDice();
            recalcDice(rerollOne.dieToSelect);
            doReroll.rerollHappened(dieToNBAAndRR.dieToSelect);
            closeDiceSelect();
        }
    }









    void openDiceSelect(int toSelect, string instructText)
    {
        flowchart.ExecuteBlock("lock/screen");
        flowchart.ExecuteBlock("show/ability dice select");
        flowchart.SetIntegerVariable("num2Select", toSelect);

        TextAdapter textAdapter = new TextAdapter();
        textAdapter.InitFromGameObject(instructions);
        textAdapter.Text = instructText;
    }

    void closeDiceSelect()
    {
        StartCoroutine(animations.playQueue()); 
        flowchart.SetIntegerVariable("activeAbility", 0);
        flowchart.ExecuteBlock("make dice NOT selectable");
        // flowchart.ExecuteBlock("unlock/screen");
    }

    public void RemoveDie()
    {
        if (spells.currentSpell == "enshit")
        {
            openDiceSelect(2, "choose two dice to remove");
            spells.player.PlayFeedbacks();
            doRemove.spendHappened();
        }
        else { openDiceSelect(1, "choose one die to remove"); }
        doRemove.spendHappened();
    }

    public void removeDieManual(int die)
    {
        flowchart.SetBooleanVariable("d"+die+"Selected", false);
        flowchart.SetIntegerVariable("d"+die+"Value", 0);
        flowchart.GetGameObjectVariable("d"+die).transform.GetChild(6).gameObject.GetComponent<MMF_Player>().PlayFeedbacks();
        doRemove.spendHappened();
        
        if (flowchart.GetIntegerVariable("activeDice") == 0)
        { flowchart.ExecuteBlock("end turn"); }
    }

    void recalcDice(int numDice)
    {
        for (int i = 0; i < numDice; i++)
        {
            if (i == 0)
            {
                flowchart.ExecuteBlock("check/all high low");
                // only want to call this once
            }
            
            flowchart.ExecuteBlock("check/single"); 
            // this deselects dice
        }
        flowchart.ExecuteBlock("calc/BA new");
    }

    int checkForVal(int val)
    {
        int numVal = 0;
        for (int i=1; i <= 7; i++)
        {
            if (flowchart.GetGameObjectVariable("d"+i).activeSelf && flowchart.GetIntegerVariable("d"+i+"Value") == val && flowchart.GetIntegerVariable("lockedDie") != i)
            {
                flowchart.SetBooleanVariable("d"+i+"Selected", true);
                numVal++;
            }
        }
        return numVal;
    }

    public void mutateDie(int die, int val)
    {
        flowchart.SetIntegerVariable("d"+die+"Value", val);
        diceControl.updateDieVisual(die, val);

        // GameObject dieObj = flowchart.GetGameObjectVariable("d"+die);
        // dieObj.transform.GetChild(4).gameObject.GetComponent<MMF_Player>().PlayFeedbacks();

        checkKind.CheckSingleDie(die);
        flowchart.SetBooleanVariable("d"+die+"Selected", false);
        flowchart.ExecuteBlock("calc/BA new");
    }

    public void addToDie(int die, int val)
    {
        int dieVal = flowchart.GetIntegerVariable("d"+die+"Value");

        if (dieVal+val < 0)       { removeDieManual(die); }
        else if (dieVal+val <= 6) { mutateDie(die, dieVal+val); }
        else if (dieVal == 6)     { diceControl.addDie(val); }
        else                      { mutateDie(die, 6); 
                                    diceControl.addDie(val-6+dieVal); }
    }






    public void setUpAbility(string abilityId, int abilitySlot)
    {
        foreach (Ability ab in allAbilities)
        {
            if (ab.abilityId == abilityId) 
            { 
                equipAbility(ab, abilitySlot);
                return;
            }
        }
    }

    public void equipAbility(Ability ability, int abilitySlot)
    {
        abilityFlowchart.SetStringVariable("ab"+abilitySlot+"Name", 
            ability.abilityName);
        abilityFlowchart.SetStringVariable("abDesc"+abilitySlot, 
            ability.abilityDesc);
        abilityFlowchart.ExecuteBlock("set up/ab"+abilitySlot);

        string colourHex;
        if (ability.abilityTags.Contains("RR")) 
             { colourHex = colours.rr; }
        else if (ability.abilityTags.Contains("mutate")) 
             { colourHex = colours.mute; }
        else if (ability.abilityTags.Contains("add"))
             { colourHex = colours.add; }
        else if (ability.abilityTags.Contains("score")) 
             { colourHex = colours.score; }
        else { colourHex = colours.misc; }

        ColorUtility.TryParseHtmlString(colourHex, out Color colour); 
        abilityFlowchart.GetGameObjectVariable("ab"+abilitySlot).GetComponent<Image>().color = colour;
        abilityFlowchart.SetStringVariable("colourAb"+abilitySlot, colourHex);

        flowchart.SetStringVariable("ab"+abilitySlot+"Func", 
            ability.abilityFunc);
        flowchart.SetBooleanVariable("ab"+abilitySlot+"Removes", 
            ability.costsDie);

        abilitiesEquiped.Add(ability); 
        // keep this if i don't want you to see an ability you've had

        // if (ability.abilityTags.Contains("gen")) 
        //     { genAbilities.Remove(ability); }
        // if (ability.abilityTags.Contains("roll")) 
        //     { rrAbilities.Remove(ability); }
        // if (ability.abilityTags.Contains("RR")) 
        //     { abilitiesRR.Add(ability); rrAbilities.Remove(ability); }
        // if (ability.abilityTags.Contains("two kind")) 
        //     { abilitiesTwoKind.Add(ability); twoKindAbilities.Remove(ability); }
        // if (ability.abilityTags.Contains("$")) 
        //     { abilitiesMoney.Add(ability); moneyAbilities.Remove(ability); }
        // if (ability.abilityTags.Contains("spend")) 
        //     { abilitiesSpend.Add(ability); spendAbilities.Remove(ability); }
    }

    void Start()
    {
        allAbilities = new List<Ability>() {
            rerollOne, rerollAll, rerollTwo4One, die4NMU, twoFours, explodingSixes, moneyToBBA, copyDie, reactivateAb, oneToOneDie, addOneToBBA, die4DoubleBBA, avgMults, oneForAllAddOne, splitOne, splitOneRand, twoToTwoDice, oneForDoubleBBA, subOneFromTwo, plusOneDie, dupeADie, doubleDieVal, flipDice, dieToNBAAndRR
        };

        setAbilityDesc();

        //TO ADD: unlock abilities from save info
        foreach (Ability ability in allAbilities)
        { if (ability.abilityRarity < 4) { ability.isUnlocked = true; }}
        //CHANGE: THIS IS FOR TESTING!!! TURN IT OFF!!!

        // sort unlocked abilities 
        foreach (Ability ability in allAbilities)
        {
            if (ability.isUnlocked) { unlockedAbilities.Add(ability); }
            // { 
            //     unlockedAbilities.Add(ability); 

            //     if (ability.abilityTags.Contains("gen"))
            //             { genAbilities.Add(ability); }
            //     if (ability.abilityTags.Contains("RR") || ability.abilityTags.Contains("roll")) 
            //             { rrAbilities.Add(ability); }
            //     if (ability.abilityTags.Contains("two kind")) 
            //             { twoKindAbilities.Add(ability); }
            //     if (ability.abilityTags.Contains("$")) 
            //         { moneyAbilities.Add(ability); }
            //     if (ability.abilityTags.Contains("spend")) 
            //         { spendAbilities.Add(ability); }
            // }            
        }
    }

    void setAbilityDesc()
    {
        colours.setColours();
        
        string bba = "<color="+colours.bba+"><b>";
        string bmu = "<color="+colours.bmu+"><b>";
        string nba = "<color="+colours.nba+"><b>";
        string nmu = "<color="+colours.nmu+"><b>";
        string money = "<color="+colours.money+"><b>";
        string rr = "<color="+colours.rr+"><b>";
        string mute = "<color="+colours.mute+"><b>";
        string add = "<color="+colours.add+"><b>";
        string spend = "<color="+colours.spend+"><b>";
        string close = "</b></color>";

        rerollOne.abilityDesc = string.Concat(rr, "reroll", close, " one die");
        rerollAll.abilityDesc = string.Concat(rr, "reroll", close, " all dice");
        rerollTwo4One.abilityDesc = string.Concat(spend, "spend one die", close, " to ", rr, "reroll", close, " two dice");
        die4NMU.abilityDesc = string.Concat(spend, "spend one die", close, " to ", nmu, "+4 bonus mult", close);
        twoFours.abilityDesc = string.Concat(mute, "turn", close, " two dice into <b>4</b>s");
        explodingSixes.abilityDesc = string.Concat(spend, "Spend one die", close, " and ", rr, "reroll", close, " all dice. If a <b>6</b> is rolled, add it to the ", nba, "bonus score", close, " and ", rr, "reroll", close, "it");
        moneyToBBA.abilityDesc = string.Concat("add ", money, "$", close, " to ", bba, "base score", close);
        copyDie.abilityDesc = string.Concat(mute, "copy", close, " one die’s value to another");
        reactivateAb.abilityDesc = "reactivate another ability";
        oneToOneDie.abilityDesc = string.Concat(mute, "+1", close, " to one die");
        addOneToBBA.abilityDesc = string.Concat("add one die’s value to ", bba, "base score", close);
        die4DoubleBBA.abilityDesc = string.Concat(spend, "spend one die", close, " to add <b>double</b> its value to ", bba, "base score", close);
        avgMults.abilityDesc = string.Concat("set the ", bmu, "base mult", close, " and ", nmu, "bonus mult", close, " equal to their average");
        oneForAllAddOne.abilityDesc = string.Concat(spend, "spend one die", close, " to ", mute, "+1", close, " all other dice");
        splitOne.abilityDesc = string.Concat(mute, "split", close, " one die into two <b>evenly</b>");
        splitOneRand.abilityDesc = string.Concat(mute, "split", close, " one die into two <b>randomly</b>"); 
        twoToTwoDice.abilityDesc = string.Concat(mute, "+2", close, " to two dice");
        oneForDoubleBBA.abilityDesc = string.Concat(spend, "spend one die", close, " to ", bba, "x2 base score", close);
        subOneFromTwo.abilityDesc = string.Concat(mute, "-1", close, " to two dice");
        plusOneDie.abilityDesc = string.Concat("<b>roll</b> and ", add, "add", close, " one new die");
        dupeADie.abilityDesc = string.Concat(add, "duplicate", close, " one die");
        doubleDieVal.abilityDesc = string.Concat(mute, "double", close, " one die's value");
        flipDice.abilityDesc = string.Concat(mute, "flip", close, " all dice upside down");
        dieToNBAAndRR.abilityDesc = string.Concat("add one die’s value to ", bba, "bonus score", close, " and ", rr, "reroll", close, " it");
    }
}
