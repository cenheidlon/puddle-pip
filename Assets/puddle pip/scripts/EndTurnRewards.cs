using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using Fungus;

public class EndTurnRewards : MonoBehaviour
{
    public Flowchart flowchart;
    public Flowchart endTurnFlowchart;

    public TurnControl turnControl;
    public UpdateGameVals gameVals;
    public Items items;
    public UIAnimations animations;
    
    public void rewardMoney()
    {
        int moneyToGive = 4;
        if (turnControl.roundOver) { moneyToGive += endTurnFlowchart.GetIntegerVariable("turnsRemaining"); }
        gameVals.addToMoney(moneyToGive);
        StartCoroutine(animations.playQueue());

        endTurnFlowchart.SetIntegerVariable("rewardMoney", moneyToGive);
        endTurnFlowchart.ExecuteBlock("update/money vis");
    }

    public void chooseRewardOpts()
    {
        List<Item> rewardList = new List<Item>();
        if (flowchart.GetBooleanVariable("gameStart"))
                { rewardList = items.zeroItems; }
        else    { rewardList = items.bossItems; }

        int numRewardItems = rewardList.Count;
        int[] possibleIndices = new int[numRewardItems];

        for (int i=0; i < numRewardItems; i++)
        {
            possibleIndices[i] = i;
        }
        // Debug.Log(possibleIndices[0]+", "+possibleIndices[1]+", "+possibleIndices[2]);

        for (int i=1; i < numRewardItems; i++)
        {
            int temp = possibleIndices[i];
            int j = Random.Range(0, i+1);
            possibleIndices[i] = possibleIndices[j];
            possibleIndices[j] = temp;
        }
        // Debug.Log(possibleIndices[0]+", "+possibleIndices[1]+", "+possibleIndices[2]);

        Item item1 = rewardList[possibleIndices[0]];
        Item item2 = rewardList[possibleIndices[1]];
        Item item3 = rewardList[possibleIndices[2]];

        setItemReward(item1, 1);
        setItemReward(item2, 2);
        setItemReward(item3, 3);
    }

    public void setItemReward(Item item, int itemSlot)
    {
        endTurnFlowchart.SetStringVariable("item"+itemSlot+"Name", item.itemID);

        GameObject itemObj = endTurnFlowchart.GetGameObjectVariable("item"+itemSlot+"Obj");
        itemObj.GetComponent<Image>().sprite = item.itemImg;

        itemObj.transform.GetChild(0).GetChild(0).gameObject.GetComponent<TMP_Text>().text = item.itemName;
        itemObj.transform.GetChild(0).GetChild(1).gameObject.GetComponent<TMP_Text>().text = item.itemDesc;
    }

    public void equipReward(string rewardName)
    {
        foreach (Item item in items.allItems)
        { if (item.itemID == rewardName) { items.equipItem(item); } }

        //OPTI: can adjust this if slow
            // make a public array w the three options, look at the selected item (flowchart int), and then get the item from the array
    }
}
