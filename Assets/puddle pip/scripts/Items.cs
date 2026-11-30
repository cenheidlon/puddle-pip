using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using Fungus;

public class Items : MonoBehaviour
{
    public Flowchart flowchart;
    public Flowchart itemFlowchart;
    public GameObject prefab;
    public Transform parent;
    public Sprite[] itemImgs;

    public Colours colours;
    public Abilities abilities;
    public CheckOfKind checkOfKind;
    public UpdateGameVals gameVals;
    public UIAnimations anim;
    public VolumeControl volume;

    public List<Item> allItems;
    public List<Item> unlockedItems;
    public List<Item> zeroItems;
    public List<Item> bossItems;
    public List<Item> genItems;
    public List<Item> baseScoreItems;
    public List<Item> newScoreItems;
    // public List<Item> bbaItems;
    // public List<Item> bmuItems;
    // public List<Item> nbaItems;
    // public List<Item> nmuItems;
    public List<Item> twoKindItems;
    public List<Item> rrItems;
    public List<Item> lowItems;
    public List<Item> highItems;
    public List<Item> evenItems;
    public List<Item> oddItems;
    public List<Item> moneyItems;
    public List<Item> addItems;
    public List<Item> spendItems;

    public List<Item> equipedItems;
    public List<Item> equipedBBA;
    public List<Item> equipedBMU;
    public List<Item> equipedNBA;
    public List<Item> equipedNMU;
    public List<Item> equipedTwoKind;
    public List<Item> equipedThreeKind;
    public List<Item> equipedFourKind;
    public List<Item> equiped2K;    // two kind but not triggered on two kind
    public List<Item> equipedRR;
    public List<Item> equipedRoll;
    public List<Item> equiped1;
    public List<Item> equiped2;
    public List<Item> equiped3;
    public List<Item> equiped4;
    public List<Item> equiped5;
    public List<Item> equiped6;
    // public List<Item> equipedLow;
    // public List<Item> equipedHigh;
    public List<Item> equipedAllLow;
    public List<Item> equipedAllHigh;
    public List<Item> equipedEven;
    public List<Item> equipedOdd;
    public List<Item> equipedStart; // activate on turn start
    public List<Item> equipedEnd;   // activate on turn end
    public List<Item> equipedPaid;  // activate when paid
    public List<Item> equipedMoney; // related to money
    public List<Item> equipedAdd;   // activate when die added
    public List<Item> equipedSpend; // activate when die removed
    public List<Item> equipedCount; // activate every n turns


    Item twoKPlusBBA = new Item(
        "twoKPlusBBA", "yellow orchid", 2,
        new List<string>() {"bba", "two kind"}, "doTwoKPlusBBA");
    Item twoKPlusBMU = new Item(
        "twoKPlusBMU", "white orchid", 3,
        new List<string>() {"bmu", "two kind"}, "doTwoKPlusBMU");
    Item twoKPlusOne = new Item(
        "twoKPlusOne", "Popping Off", 4,
        new List<string>() {"nba", "two kind"}, "doTwoKPlusOne");
    Item startTwoKPlusBBA = new Item(
        "startTwoKPlusBBA", "green gem", 0,
        new List<string>() {"bba", "start", "2k"}, "doStartTwoKPlusBBA");
    Item endTwoKPlusNMU = new Item(
        "endTwoKPlusNMU", "blue gem", 0,
        new List<string>() {"nmu", "end", "2k"}, "doEndTwoKPlusNMU");

    Item rerollPlusBMU = new Item(
        "rerollPlusBMU", "sunflower", 1,
        new List<string>() {"bmu", "RR"}, "doRerollPlusBMU");
    Item rerollPaid = new Item(
        "rerollPaid", "gold", 0,
        new List<string>() {"$", "RR"}, "doRerollPaid");
    Item rollBBAAndNBA = new Item(
        "rollBBAAndNBA", "geranium", 3,
        new List<string>() {"bba", "nba", "roll"}, "doRollBBAAndNBA");

    Item roll1BBA = new Item(
        "roll1BBA", "grey marble", 0,
        new List<string>() {"bba", "1"}, "doRoll1BBA");
    Item roll2BBA = new Item(
        "roll2BBA", "purple marble", 1,
        new List<string>() {"bba", "2"}, "doRoll2BBA");
    Item roll3BBA = new Item(
        "roll3BBA", "light blue marble", 1,
        new List<string>() {"bba", "3"}, "doRoll3BBA");
    Item roll4NBA = new Item(
        "roll4NBA", "light green marble", 1,
        new List<string>() {"nba", "4"}, "doRoll4NBA");
    Item roll5NBA = new Item(
        "roll5NBA", "yellow marble", 1,
        new List<string>() {"nba", "5"}, "doRoll5NBA");
    Item roll6NBA = new Item(
        "roll6NBA", "orange marble", 0,
        new List<string>() {"nba", "6"}, "doRoll6NBA");

    Item roll1BMU = new Item(
        "roll1BMU", "black marble", 1,
        new List<string>() {"bmu", "1"}, "doRoll1BMU");
    Item roll2BMU = new Item(
        "roll2BMU", "pink marble", 1,
        new List<string>() {"bmu", "2"}, "doRoll2BMU");
    Item roll3BMU = new Item(
        "roll3BMU", "dark blue marble", 1,
        new List<string>() {"bmu", "3"}, "doRoll3BMU");
    Item roll4NMU = new Item(
        "roll4NMU", "dark green marble", 1,
        new List<string>() {"nmu", "4"}, "doRoll4NMU");
    Item roll5NMU = new Item(
        "roll5NMU", "gold marble", 1,
        new List<string>() {"nmu", "5"}, "doRoll5NMU");
    Item roll6NMU = new Item(
        "roll6NMU", "red marble", 1,
        new List<string>() {"nmu", "6"}, "doRoll6NMU");

    Item rollEvenBMU = new Item(
        "rollEvenBMU", "purple gemstone", 1,
        new List<string>() {"bmu", "even"}, "doRollEvenBMU");
    Item rollEvenBBA = new Item(
        "rollEvenBBA", "pink gemstone", 3,
        new List<string>() {"bba", "even"}, "doRollEvenBBA");
    Item rollOddNMU = new Item(
        "rollOddNMU", "blue gemstone", 1,
        new List<string>() {"nmu", "odd"}, "doRollOddNMU");
    Item rollOddNBA = new Item(
        "rollOddNBA", "green gemstone", 3,
        new List<string>() {"nba", "odd"}, "doRollOddNBA");

    Item roll5Paid = new Item(
        "roll5Paid", "carrot", 2,
        new List<string>() {"$", "5"}, "doRoll5Paid");

    Item rollLowGetPaid = new Item(
        "rollLowGetPaid", "yellow gemstone", 3,
        new List<string>() {"1", "2", "3", "$"}, "doRollLowGetPaid");
        public Item rollLowGetPaid1 = new Item("rollLowGetPaid1", 
            "doRollLowGetPaid1");
        public Item rollLowGetPaid2 = new Item("rollLowGetPaid2", 
            "doRollLowGetPaid2");
        public Item rollLowGetPaid3 = new Item("rollLowGetPaid3", 
            "doRollLowGetPaid3");

    Item paidForHalf = new Item(
        "paidForHalf", "", 4,
        new List<string>() {"$", "3", "4", "coin"}, "doPaidForHalf");
        Item paidForHalf3 = new Item("paidForHalf3", "doPaidForHalf3");
        Item paidForHalf4 = new Item("paidForHalf4", "doPaidForHalf4");
    Item paidFor6 = new Item(
        "paidFor6", "acorn", 3,
        new List<string>() {"$", "coin"}, "doPaidFor6");

    Item allHighBMU = new Item(
        "allHighBMU", "clover", 3,
        new List<string>() {"bmu", "all high"}, "doAllHighBMU");
    Item allLowNMU = new Item(
        "allLowNMU", "four-leaf clover", 3,
        new List<string>() {"nmu", "all low"}, "doAllLowNMU");

    Item addDieNMU = new Item(
        "addDieNMU", "pink crystal", 2,
        new List<string>() {"nmu", "add"}, "doAddDieNMU");

    Item spendDieNMU = new Item(
        "spendDieNMU", "yellow crystal", 3,
        new List<string>() {"nmu", "spend"}, "doSpendDieNMU");

    Item paidNMU = new Item(
        "paidNMU", "pink orchid", 3,
        new List<string>() {"paid", "nmu"}, "doPaidNMU");

    Item paidAtStart = new Item(
        "paidAtStart", "silver", 0,
        new List<string>() {"start", "$"}, "doPaidAtStart");
    Item startRandBBA = new Item(
        "startRandBBA", "log", 1,
        new List<string>() {"start", "bba"}, "doStartRandBBA");
    Item startBMU = new Item(
        "startBMU", "red mushroom", 2,
        new List<string>() {"start", "bmu"}, "doStartBMU");
    Item startNMU = new Item(
        "startNMU", "brown mushroom", 2,
        new List<string>() {"start", "nmu"}, "doStartNMU");
    Item startBBAPerItem = new Item(
        "startBBAPerItem", "green apple", 2,
        new List<string>() {"start", "bba"}, "doStartBBAPerItem");
    Item firstDieTwice = new Item(
        "firstDieTwice", "daisy", 1,
        new List<string>() {"bba", "start"}, "doFirstDieTwice");
    Item immediateReroll = new Item(
        "immediateReroll", "red leaf", 3,
        new List<string>() {"start", "RR"}, "doImmediateReroll"); //False Start

    Item nTurnsBBA = new Item(
        "nTurnsBBA", "orange leaf", 1,
        new List<string>() {"bba", "start", "turns"}, "doNTurnsBBA");
    Item nTurnsNBA = new Item(
        "nTurnsNBA", "yellow leaf", 3,
        new List<string>() {"nba", "start", "turns"}, "doNTurnsNBA");

    Item lowestToBMU = new Item(
        "lowestToBMU", "red gem", 1,
        new List<string>() {"bmu", "end"}, "doLowestToBMU");
    Item doubleLowestToNMU = new Item(
        "doubleLowestToNMU", "yellow gem", 3,
        new List<string>() {"nmu", "end"}, "doDoubleLowestToNMU");
    Item lessBMUAndNMU = new Item(
        "lessBMUAndNMU", "stick", 3,
        new List<string>() {"bmu", "nmu", "end"}, "doLessBMUAndNMU");
    Item moneyToBBA = new Item(
        "moneyToBBA", "acorn", 2,
        new List<string>() {"bba", "money", "end"}, "doMoneyToBBA");
    Item totalDiceToNMU = new Item(
        "totalDiceToNMU", "red apple", 3,
        new List<string>() {"nmu", "end"}, "doTotalDiceToNMU");
    

    // Item name = new Item(
    //     "", "", 1,
    //     new List<string>() {""}, "do");
    
    // tags are used for activating !!! 



    void doTwoKPlusBBA()
    { gameVals.addToScore("baseBA", 1); anim.animQ.Add(anim.animItem(twoKPlusBBA.itemSpot)); }
    
    void doTwoKPlusBMU()
    { gameVals.addToScore("baseMU", 1); anim.animQ.Add(anim.animItem(twoKPlusBMU.itemSpot)); }
    
    void doTwoKPlusOne()
    {
        float currentDice = (float) flowchart.GetIntegerVariable("currentDice");
        float activeDice = (float) flowchart.GetIntegerVariable("activeDice");
        abilities.addToDie(Random.Range(1, (int) Mathf.Min(currentDice, activeDice)), 1);
        anim.animQ.Add(anim.animItem(twoKPlusOne.itemSpot));
    }

    void doStartTwoKPlusBBA()
    {
        List<int> dupes = checkOfKind.hasDupes();
        if (dupes.Count > 1)
        {
            gameVals.addToScore("baseBA", 10);
            anim.animQ.Add(anim.animOfKind(new List<int>() {dupes[0], dupes[1]}));
            anim.animQ.Add(anim.animItem(startTwoKPlusBBA.itemSpot));
        }
    }

    void doEndTwoKPlusNMU()
    {
        Debug.Log("end2K reached");
        List<int> dupes = checkOfKind.hasDupes();
        if (dupes.Count > 1)
        { 
            gameVals.addToScore("newMU", 1);
            anim.animQ.Add(anim.animOfKind(new List<int>() {dupes[0], dupes[1]}));
            anim.animQ.Add(anim.animItem(endTwoKPlusNMU.itemSpot));
        }
    }

    void doRerollPlusBMU()
    { gameVals.addToScore("baseMU", 1); anim.animQ.Add(anim.animItem(rerollPlusBMU.itemSpot)); }
    
    void doRerollPaid()
    { gameVals.addToMoney(2); anim.animQ.Add(anim.animItem(rerollPaid.itemSpot)); }
    
    void doRollBBAAndNBA()
    { gameVals.addToScore("baseBA", 2); gameVals.addToScore("newBA", 2); anim.animQ.Add(anim.animItem(rollBBAAndNBA.itemSpot)); }

    void doRoll1BBA() 
    { gameVals.addToScore("baseBA", 7); anim.animQ.Add(anim.animItem(roll1BBA.itemSpot)); }
    void doRoll2BBA() 
    { gameVals.addToScore("baseBA", 7); anim.animQ.Add(anim.animItem(roll2BBA.itemSpot)); }
    void doRoll3BBA() 
    { gameVals.addToScore("baseBA", 7); anim.animQ.Add(anim.animItem(roll3BBA.itemSpot)); }
    void doRoll4NBA() 
    { gameVals.addToScore("newBA", 5); anim.animQ.Add(anim.animItem(roll4NBA.itemSpot)); }
    void doRoll5NBA() 
    { gameVals.addToScore("newBA", 5); anim.animQ.Add(anim.animItem(roll5NBA.itemSpot)); }
    void doRoll6NBA() 
    { gameVals.addToScore("newBA", 5); anim.animQ.Add(anim.animItem(roll6NBA.itemSpot)); }

    void doRoll1BMU() 
    { gameVals.addToScore("baseMU", 4); anim.animQ.Add(anim.animItem(roll1BMU.itemSpot)); }
    void doRoll2BMU() 
    { gameVals.addToScore("baseMU", 4); anim.animQ.Add(anim.animItem(roll2BMU.itemSpot)); }
    void doRoll3BMU() 
    { gameVals.addToScore("baseMU", 4); anim.animQ.Add(anim.animItem(roll3BMU.itemSpot)); }
    void doRoll4NMU() 
    { gameVals.addToScore("newMU", 4); anim.animQ.Add(anim.animItem(roll4NMU.itemSpot)); }
    void doRoll5NMU() 
    { gameVals.addToScore("newMU", 4); anim.animQ.Add(anim.animItem(roll5NMU.itemSpot)); }
    void doRoll6NMU() 
    { gameVals.addToScore("newMU", 4); anim.animQ.Add(anim.animItem(roll6NMU.itemSpot)); }

    void doRollEvenBMU()
    { gameVals.addToScore("baseMU", 1); anim.animQ.Add(anim.animItem(rollEvenBMU.itemSpot)); }
    void doRollEvenBBA()
    { gameVals.addToScore("baseBA", 5); anim.animQ.Add(anim.animItem(rollEvenBBA.itemSpot)); }

    void doRollOddNMU()
    { gameVals.addToScore("newMU", 1); anim.animQ.Add(anim.animItem(rollOddNMU.itemSpot)); }
    void doRollOddNBA()
    { gameVals.addToScore("newBA", 5); anim.animQ.Add(anim.animItem(rollOddNBA.itemSpot)); }

    void doRoll5Paid()
    { gameVals.addToMoney(5); anim.animQ.Add(anim.animItem(roll5Paid.itemSpot)); }

    void doRollLowGetPaid1()
    { gameVals.addToMoney(1); anim.animQ.Add(anim.animItem(rollLowGetPaid.itemSpot)); }
    void doRollLowGetPaid2()
    { gameVals.addToMoney(2); anim.animQ.Add(anim.animItem(rollLowGetPaid.itemSpot)); }
    void doRollLowGetPaid3()
    { gameVals.addToMoney(3); anim.animQ.Add(anim.animItem(rollLowGetPaid.itemSpot)); }

    void doPaidForHalf3()
    {
        if (flipCoin()) 
        { gameVals.addToMoney(7); anim.animQ.Add(anim.animItem(paidForHalf.itemSpot)); }
    }
    void doPaidForHalf4() { doPaidForHalf3(); }

    void doPaidFor6()
    {
        for (int i=1; i <= 7; i++)
        {
            if (flowchart.GetGameObjectVariable("d"+i).activeSelf && flowchart.GetIntegerVariable("d"+i+"Value")==6)
            {
                if (flipCoin())
                { gameVals.addToMoney(6); anim.animQ.Add(anim.animItem(paidFor6.itemSpot)); }
            }
        }
    }

    void doAllHighBMU()
    { gameVals.addToScore("baseMU", 4); anim.animQ.Add(anim.animItem(allHighBMU.itemSpot)); }
    void doAllLowNMU()
    { gameVals.addToScore("newMU", 5); anim.animQ.Add(anim.animItem(allLowNMU.itemSpot)); }

    void doAddDieNMU()
    { gameVals.addToScore("newMU", 1); anim.animQ.Add(anim.animItem(addDieNMU.itemSpot)); }

    void doSpendDieNMU()
    { gameVals.addToScore("newMU", 2); anim.animQ.Add(anim.animItem(spendDieNMU.itemSpot)); }

    void doPaidNMU()
    { gameVals.addToScore("newMU", 2); anim.animQ.Add(anim.animItem(paidNMU.itemSpot)); }
    
    void doPaidAtStart()
    { gameVals.addToMoney(3); anim.animQ.Add(anim.animItem(paidAtStart.itemSpot)); }

    void doStartRandBBA()
    { gameVals.addToScore("baseBA", Random.Range(0,28)); anim.animQ.Add(anim.animItem(startRandBBA.itemSpot)); }
    void doStartBMU() 
    { gameVals.addToScore("baseMU", 7); anim.animQ.Add(anim.animItem(startBMU.itemSpot)); }
    void doStartNMU() 
    { gameVals.addToScore("newMU", 5); anim.animQ.Add(anim.animItem(startNMU.itemSpot)); }

    void doStartBBAPerItem()
    { gameVals.addToScore("baseBA", equipedItems.Count); anim.animQ.Add(anim.animItem(startBBAPerItem.itemSpot)); }

    void doFirstDieTwice()
    { gameVals.addToScore("baseBA", flowchart.GetIntegerVariable("d1Value")*2); anim.animQ.Add(anim.animItem(firstDieTwice.itemSpot)); }

    void doImmediateReroll()
    { abilities.doRerollAll(); anim.animQ.Add(anim.animItem(immediateReroll.itemSpot));}



    public bool inTurn = true;
    int turnCountNTBBA = 0;
    void doNTurnsBBA()
    {
        if (turnCountNTBBA < 10)
        {
            turnCountNTBBA++;
            GameObject itemSpot = anim.allItemSpots[nTurnsBBA.itemSpot];
            itemSpot.transform.GetChild(2).GetChild(0).GetComponent<TMP_Text>().text = (turnCountNTBBA).ToString();
        }
        
        if (turnCountNTBBA == 10 && inTurn)
        {
            gameVals.addToScore("baseBA", 100); 
            anim.animQ.Add(anim.animItem(nTurnsBBA.itemSpot));
            turnCountNTBBA = 0;
        }
    }

    int turnCountNTNBA = 0;
    void doNTurnsNBA()
    {
        if (turnCountNTNBA < 4)
        {
            turnCountNTNBA++;
            GameObject itemSpot = anim.allItemSpots[nTurnsNBA.itemSpot];
            itemSpot.transform.GetChild(2).GetChild(0).GetComponent<TMP_Text>().text = (turnCountNTNBA).ToString();
        }

        if (turnCountNTNBA == 4 && inTurn)
        {
            int nba = flowchart.GetIntegerVariable("newBA");
            gameVals.addToScore("newBA", (int) nba*3);
            // flowchart.SetIntegerVariable("newBA", (int) *4);
            // StartCoroutine(anim.updateVis());
            anim.animQ.Add(anim.animItem(nTurnsNBA.itemSpot));
            turnCountNTNBA = 0;
        }
    }



    void doLowestToBMU()
    { gameVals.addToScore("baseMU", getLowest()); anim.animQ.Add(anim.animItem(lowestToBMU.itemSpot)); }
    void doDoubleLowestToNMU()
    { gameVals.addToScore("newMU", (int) getLowest()*2); anim.animQ.Add(anim.animItem(doubleLowestToNMU.itemSpot)); }

    void doLessBMUAndNMU()
    {
        if (flowchart.GetIntegerVariable("activeDice") < 4)
        {
            gameVals.addToScore("baseMU", 4);
            gameVals.addToScore("newMU", 4);
            anim.animQ.Add(anim.animItem(lessBMUAndNMU.itemSpot));
        }
    }

    void doMoneyToBBA()
    { gameVals.addToScore("baseBA", itemFlowchart.GetIntegerVariable("money")); anim.animQ.Add(anim.animItem(moneyToBBA.itemSpot)); }
    

    void doTotalDiceToNMU()
    { gameVals.addToScore("newMU", flowchart.GetIntegerVariable("activeDice")); anim.animQ.Add(anim.animItem(totalDiceToNMU.itemSpot)); }






    int getLowest()
    {
        List<int> diceVals = new List<int>();
        for (int i=1; i <= 7; i++)
        {
            int die = flowchart.GetIntegerVariable("d"+i+"Value");
            if (die > 0) { diceVals.Add(die); }
        }
        return diceVals.Min();
    }

    bool hasProb;
    bool flipCoin()
    {
        if (hasProb) { return Random.Range(0, 4) <= 2; }
        else         { return Random.Range(0, 2) == 1; }

        // can make this to two coins if i want to do the coin flip animation idea
        // save result (t/f) -> play corresponding anim 
    }

    public void resetOnceCounters()
    {
        //
    }




    public void equipTestItem() // this is for testing !!!
    {
        // equipItem(twoKPlusBBA);
        // equipItem(rerollPlusBMU);
        // equipItem(rerollPaid);
        // equipItem(roll2BBA);
        // equipItem(rollEvenBMU);
        // equipItem(rollOddNMU);
        // equipItem(roll5Paid);
        // equipItem(rollLowGetPaid);
        // equipItem(allHighBMU);
        // equipItem(allLowNMU);
        // equipItem(paidAtStart);
        // equipItem(startBMU);
        // equipItem(paidNMU);
        // equipItem(startBBAPerItem);
        // equipItem(endTwoKPlusNMU);
    }

    public void equipItem(Item item)
    {
        equipedItems.Add(item);
        updateItemListsOnEquip(item);        

        // add item to HUD
        int index = itemFlowchart.GetIntegerVariable("slotNum");
        //TO ADD: if item slotNum > available slots

        GameObject itemObj = this.gameObject.transform.GetChild(0).GetChild(index).gameObject;
        itemObj.GetComponent<Image>().sprite = item.itemImg;
        itemObj.SetActive(true);

        volume.setItemVol(itemObj.transform.GetChild(3).gameObject.GetComponent<AudioSource>());

        GameObject itemTooltip = itemObj.transform.GetChild(0).gameObject;
        itemTooltip.SetActive(false);
        itemTooltip.transform.GetChild(0).gameObject.GetComponent<TMP_Text>().text = item.itemName;
        itemTooltip.transform.GetChild(1).gameObject.GetComponent<TMP_Text>().text = item.itemDesc;

        itemFlowchart.SetIntegerVariable("slotNum", index+1);
        item.itemSpot = index;

        if (item.itemTags.Contains("turns"))
        { itemObj.transform.GetChild(2).gameObject.SetActive(true); }
    }

    void updateItemListsOnEquip(Item item)
    {
        if (item.itemRarity == 0) { zeroItems.Remove(item); }
        if (item.itemRarity == 6) { bossItems.Remove(item); }
        if (item.itemTags.Contains("gen")) { genItems.Remove(item); }

        if (item.itemTags.Contains("start")) { equipedStart.Add(item); }
        if (item.itemTags.Contains("end")) { equipedEnd.Add(item); }

        if (rrItems.Contains(item)) { rrItems.Remove(item); }
        if (item.itemTags.Contains("RR"))    { equipedRR.Add(item); }
        if (item.itemTags.Contains("roll"))  { equipedRoll.Add(item); }
        if (item.itemTags.Contains("turns")) { equipedCount.Add(item); }
        
        if (item.itemTags.Contains("2k")) 
            { equiped2K.Add(item);  twoKindItems.Remove(item); }
        if (item.itemTags.Contains("bba")) 
            { equipedBBA.Add(item); baseScoreItems.Remove(item); }
        if (item.itemTags.Contains("bmu")) 
            { equipedBMU.Add(item); baseScoreItems.Remove(item); }
        if (item.itemTags.Contains("nba")) 
            { equipedNBA.Add(item); newScoreItems.Remove(item); }
        if (item.itemTags.Contains("nmu")) 
            { equipedNMU.Add(item); newScoreItems.Remove(item); }
        if (item.itemTags.Contains("two kind")) 
            { equipedTwoKind.Add(item); twoKindItems.Remove(item); }

        if (item.itemTags.Contains("1"))
        {
            switch(item.itemID)
            {
                case "rollLowGetPaid":
                    equiped1.Add(rollLowGetPaid1);
                    break;
                default:
                    equiped1.Add(item);
                    break;
            }

            lowItems.Remove(item);
        }
        if (item.itemTags.Contains("2"))
        {
            switch(item.itemID)
            {
                case "rollLowGetPaid":
                    equiped2.Add(rollLowGetPaid2);
                    break;
                default:
                    equiped2.Add(item);
                    break;
            }

            lowItems.Remove(item);
        }
        if (item.itemTags.Contains("3"))
        {
            switch(item.itemID)
            {
                case "rollLowGetPaid":
                    equiped3.Add(rollLowGetPaid3);
                    break;
                case "paidForHalf":
                    equiped3.Add(paidForHalf3);
                    break;
                default:
                    equiped3.Add(item);
                    break;
            }

            lowItems.Remove(item);
        }
        if (item.itemTags.Contains("4"))
        {
            switch(item.itemID)
            {
                case "paidForHalf":
                    equiped4.Add(paidForHalf4);
                    break;
                default:
                    equiped4.Add(item);
                    break;
            }
            
            highItems.Remove(item);
        }
        if (item.itemTags.Contains("5"))
        {
            equiped5.Add(item);
            highItems.Remove(item);
        }
        if (item.itemTags.Contains("6"))
        {
            equiped6.Add(item);
            highItems.Remove(item);
        }
        // if (item.itemTags.Contains("low")) { equipedLow.Add(item); }
        // if (item.itemTags.Contains("high")) { equipedHigh.Add(item); }
        if (item.itemTags.Contains("all low")) 
            { equipedAllLow.Add(item); highItems.Remove(item); }
        if (item.itemTags.Contains("all high")) 
            { equipedAllHigh.Add(item); lowItems.Remove(item); }
        if (item.itemTags.Contains("even"))
            { equipedEven.Add(item); evenItems.Remove(item); }
        if (item.itemTags.Contains("odd")) 
            { equipedOdd.Add(item); oddItems.Remove(item); }
        if (item.itemTags.Contains("paid"))
            { equipedPaid.Add(item); moneyItems.Remove(item); }
        if (item.itemTags.Contains("$"))
            { equipedMoney.Add(item); moneyItems.Remove(item); }
        if (item.itemTags.Contains("add"))
            { equipedAdd.Add(item); addItems.Remove(item); }
        if (item.itemTags.Contains("spend"))
            { equipedSpend.Add(item); spendItems.Remove(item); }
    }




    void Start()
    {
        allItems = new List<Item>() { 
            twoKPlusBBA, twoKPlusBMU, twoKPlusOne, startTwoKPlusBBA, endTwoKPlusNMU,
            rerollPlusBMU, rerollPaid, rollBBAAndNBA, 
            roll1BBA, roll2BBA, roll3BBA, roll4NBA, roll5NBA, roll6NBA,
            roll1BMU, roll2BMU, roll3BMU, roll4NMU, roll5NMU, roll6NMU,
            rollEvenBMU, rollEvenBBA, rollOddNMU, rollOddNBA,
            roll5Paid, rollLowGetPaid, paidForHalf, paidFor6,
            allHighBMU, allLowNMU, 
            addDieNMU,
            spendDieNMU,
            paidNMU,
            paidAtStart, startRandBBA, startBMU, startNMU, startBBAPerItem, firstDieTwice, immediateReroll,
            nTurnsBBA, nTurnsNBA,
            lowestToBMU, doubleLowestToNMU, lessBMUAndNMU, moneyToBBA, totalDiceToNMU
        };

        setItemDesc();
        setItemImgs();
        setItemSlots();

        //TO ADD: unlock items from save info
        foreach (Item item in allItems)
        { if (item.itemRarity < 4) { item.isUnlocked = true; }}
        //CHANGE: THIS IS FOR TESTING!!! TURN IT OFF!!!

        //TO ADD: load this from save info
        hasProb = false;

        // sort unlocked items
        foreach (Item item in allItems)
        {
            if (item.isUnlocked)
            {
                unlockedItems.Add(item);

                if (item.itemRarity == 0) { zeroItems.Add(item); }
                if (item.itemRarity == 6) { bossItems.Add(item); }
                if (item.itemTags.Contains("gen")) { genItems.Add(item); }
                // if (item.itemTags.Contains("bba")) { bbaItems.Add(item); }
                // if (item.itemTags.Contains("bmu")) { bmuItems.Add(item); }
                // if (item.itemTags.Contains("nba")) { nbaItems.Add(item); }
                // if (item.itemTags.Contains("nmu")) { nmuItems.Add(item); }
                if (item.itemTags.Contains("bba") || item.itemTags.Contains("bmu")) 
                        { baseScoreItems.Add(item); }
                if (item.itemTags.Contains("nba") || item.itemTags.Contains("nmu")) 
                        { newScoreItems.Add(item); }
                if (item.itemTags.Contains("twoKind") || item.itemTags.Contains("2k")) 
                        { twoKindItems.Add(item); }
                if (item.itemTags.Contains("RR") || item.itemTags.Contains("roll"))
                        { rrItems.Add(item); }
                if (item.itemTags.Contains("1") || item.itemTags.Contains("2") || item.itemTags.Contains("3") || item.itemTags.Contains("all low"))
                        { lowItems.Add(item); rrItems.Add(item); }
                if (item.itemTags.Contains("4") || item.itemTags.Contains("5") || item.itemTags.Contains("6") || item.itemTags.Contains("all high"))
                        { highItems.Add(item); rrItems.Add(item); }
                if (item.itemTags.Contains("even")) 
                        { evenItems.Add(item); rrItems.Add(item); }
                if (item.itemTags.Contains("odd")) 
                        { oddItems.Add(item); rrItems.Add(item); }
                if (item.itemTags.Contains("$") || item.itemTags.Contains("paid"))
                        { moneyItems.Add(item); }
                if (item.itemTags.Contains("add"))   { addItems.Add(item); }
                if (item.itemTags.Contains("spend")) { spendItems.Add(item); }
            }
        } 
    }

    void setItemDesc()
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

        twoKPlusBBA.itemDesc = string.Concat("if: <b>two of a kind</b>, then: ", bba, "+1 base score", close);
        twoKPlusBMU.itemDesc = string.Concat("if: <b>two of a kind</b>, then: ", bmu, "+1 base mult", close);
        twoKPlusOne.itemDesc = string.Concat("if: <b>two of a kind</b>, then: ", mute, "+1 to random die", close);
        startTwoKPlusBBA.itemDesc = string.Concat("at turn start, if: <b>two of a kind</b>, then: ", bba, "+10 base score", close);
        endTwoKPlusNMU.itemDesc = string.Concat("at turn end, if: <b>two of a kind</b>, then: ", nmu, "+1 bonus mult", close);

        rerollPlusBMU.itemDesc = string.Concat("when ", rr, "reroll", close, " a die: ", bmu, "+1 base mult", close);
        rerollPaid.itemDesc = string.Concat("when ", rr, "reroll", close, " a die: ", money, "+$2", close);
        rollBBAAndNBA.itemDesc = string.Concat("when <b>roll</b> a die: ", bba, "+2 base score", close, " and ", nba, "+2 bonus score", close);

        roll1BBA.itemDesc = string.Concat("when <b>roll 1</b>: ", bba, "+7 base score", close);
        roll2BBA.itemDesc = string.Concat("when <b>roll 2</b>: ", bba, "+7 base score", close);
        roll3BBA.itemDesc = string.Concat("when <b>roll 3</b>: ", bba, "+7 base score", close);

        roll4NBA.itemDesc = string.Concat("when <b>roll 4</b>: ", nba, "+5 bonus score", close);
        roll5NBA.itemDesc = string.Concat("when <b>roll 5</b>: ", nba, "+5 bonus score", close);
        roll6NBA.itemDesc = string.Concat("when <b>roll 6</b>: ", nba, "+5 bonus score", close);

        roll1BMU.itemDesc = string.Concat("when <b>roll 1</b>: ", bmu, "+4 base mult", close);
        roll2BMU.itemDesc = string.Concat("when <b>roll 2</b>: ", bmu, "+4 base mult", close);
        roll3BMU.itemDesc = string.Concat("when <b>roll 3</b>: ", bmu, "+4 base mult", close);

        roll4NMU.itemDesc = string.Concat("when <b>roll 4</b>: ", nmu, "+4 bonus mult", close);
        roll5NMU.itemDesc = string.Concat("when <b>roll 5</b>: ", nmu, "+4 bonus mult", close);
        roll6NMU.itemDesc = string.Concat("when <b>roll 6</b>: ", nmu, "+4 bonus mult", close);

        rollEvenBMU.itemDesc = string.Concat("when <b>roll even</b>: ", bmu, "+1 base mult", close);
        rollEvenBBA.itemDesc = string.Concat("when <b>roll even</b>: ", bba, "+5 base score", close);
        rollOddNMU.itemDesc = string.Concat("when <b>roll odd</b>: ", nmu, "+1 bonus mult", close);
        rollOddNBA.itemDesc = string.Concat("when <b>roll odd</b>: ", nba, "+5 bonus score", close);

        roll5Paid.itemDesc = string.Concat("when <b>roll 5</b>: ", money, "+$4", close);
        
        rollLowGetPaid.itemDesc = string.Concat("when <b>roll < 4</b>: gain ", money, "$[rolled value]", close);

        paidForHalf.itemDesc = string.Concat("when <b>roll 3 or 4</b>: 50% chance of ", money, "+$7", close);
        paidFor6.itemDesc = string.Concat("at turn end, each <b>6</b> has a 50% chance of ", money, "+$12", close);
        
        allHighBMU.itemDesc = string.Concat("if: <b>all dice > 3</b>, then: ", bmu, "+4 base mult", close);
        allLowNMU.itemDesc = string.Concat("if: <b>all dice < 4</b>, then: ", nmu, "+5 bonus mult", close);

        addDieNMU.itemDesc = string.Concat("when ", add, "die created", close, ": ", nmu, "+1 bonus mult", close);

        spendDieNMU.itemDesc = string.Concat("when ", spend, "die removed", close, ": ", nmu, "+2 bonus mult", close);

        paidNMU.itemDesc = string.Concat("when: gain ", money, "$", close, ", then: ", nmu, "+2 bonus mult", close);

        paidAtStart.itemDesc = string.Concat(money, "+$3", close, " at turn start");

        startRandBBA.itemDesc = string.Concat(bba, "+[0-27] base score", close, " at turn start");
        startBMU.itemDesc = string.Concat(bmu, "+7 base mult", close, " at turn start");
        startNMU.itemDesc = string.Concat(nmu, "+5 bonus mult", close, " at turn start");
        startBBAPerItem.itemDesc = string.Concat("at turn start, ", bba, "+1 base score", close, " for each owned <b>item</b>"); 
        firstDieTwice.itemDesc = string.Concat("<b>2x</b> the value of the <b>first die</b> is added to the ", bba, "base score", close); 
        immediateReroll.itemDesc = string.Concat("immediately ", rr, "reroll", close, " initial dice roll");

        nTurnsBBA.itemDesc = string.Concat(bba, "+100 base score", close, " every <b>10 turns</b>");
        nTurnsNBA.itemDesc = string.Concat(nba, "x4 bonus score", close, " every <b>4 turns</b>");

        lowestToBMU.itemDesc = string.Concat("at turn end, add lowest die to ", bmu, "base mult", close); 
        doubleLowestToNMU.itemDesc = string.Concat("at turn end, add double the lowest die to ", nmu, "bonus mult", close); 
        lessBMUAndNMU.itemDesc = string.Concat("if end turn with <b>< 4 dice</b>: ", bmu, "+4 base mult", close, " and ", nmu, "+4 bonus mult", close);
        moneyToBBA.itemDesc = string.Concat("at turn end, ", bba, "+2 base score", close, " for every ", money, "$", close, " held");
        totalDiceToNMU.itemDesc = string.Concat("at turn end, ", nmu, "+2 bonus mult", close, " per <b>die</b> held");
    }

    void setItemImgs()
    {
        int numImgs = itemImgs.Length;
        string[] itemImgNames = new string[numImgs];
        for (int i=0; i < numImgs; i++) { itemImgNames[i] = itemImgs[i].name; }

        foreach (Item item in allItems)
        {
            int imgIndex = System.Array.IndexOf(itemImgNames, item.itemID);
            if (imgIndex != -1) { item.itemImg = itemImgs[imgIndex]; }
        }
    }

    void setItemSlots()
    {
        anim.allItemSpots = new GameObject[48]; 
        //CHANGE: num items in panel if > 48

        anim.allItemSpots[0] = GameObject.Find("/gameHUD/itemPanel/items/item1");
        anim.allItemSpots[1] = GameObject.Find("/gameHUD/itemPanel/items/item2");
        volume.sfx.Add(anim.allItemSpots[0].transform.GetChild(3).gameObject.GetComponent<AudioSource>());
        volume.sfx.Add(anim.allItemSpots[1].transform.GetChild(3).gameObject.GetComponent<AudioSource>());

        for (int i = 3; i <= 48; i++)
        {
            GameObject newItem = Instantiate(prefab, parent);
            newItem.name = "item"+i;
            newItem.SetActive(false);
            volume.sfx.Add(newItem.transform.GetChild(3).gameObject.GetComponent<AudioSource>());

            anim.allItemSpots[i-1] = newItem;
        }
    }
}