using UnityEngine;
using Fungus;
using MoreMountains.Feedbacks;

public class UpdateGameVals : MonoBehaviour
{
    public Flowchart flowchart;
    public Flowchart itemFlowchart;
    public MMF_Player[] scorePlayers; 

    public Items items;
    public UIAnimations animations;

    public int moneyEarned;

    public void addToScore(string score, int amount)
    {
        switch(score)
        {
            case "baseBA": 
            animations.animQ.Add(animations.animScore(scorePlayers[0], amount, score));
            break;

            case "baseMU":
            animations.animQ.Add(animations.animScore(scorePlayers[1], amount, score));
            break;

            case "newBA":
            animations.animQ.Add(animations.animScore(scorePlayers[2], amount, "newBAPlus"));
            break;

            case "newMU":
            animations.animQ.Add(animations.animScore(scorePlayers[3], amount, score));
            break;
        }
    }

    public void addToMoney(int amount)
    {
        moneyEarned += amount;

        if (!flowchart.GetBooleanVariable("turnEnded"))
        {
            foreach (Item item in items.equipedPaid)
            {
                items.SendMessage(item.itemFunc);
            }
        }

        animations.animQ.Add(animations.animScore(scorePlayers[4], amount, "money"));
    }
}
