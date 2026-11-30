using UnityEngine;
using TMPro;
using Fungus;

public class SetUpSummary : MonoBehaviour
{
    public Flowchart summaryFlowchart;
    public TMP_Text timeText;
    public TMP_Text longestRunText;
    public TMP_Text numRollsText;
    public TMP_Text diceCreatedText;
    public TMP_Text diceRemovedText;
    public TMP_Text shopVisText;
    public TMP_Text moneyEarnedText;

    public TurnControl turnCont;
    public RollDice rollDice;
    public SetUpShop shop;
    public UpdateGameVals gameVals;
    public DoDieRemove doRemove;

    public void setTime(string time)
    { timeText.text = "run time:  "+time; }

    public void setSummaryText()
    {
        longestRunText.text = "longest distance in a turn:  "+turnCont.mostDistance.ToString();
        numRollsText.text = "dice rolled:  "+rollDice.numRolls.ToString();
        diceCreatedText.text = "dice created: "+rollDice.diceCreated.ToString();
        diceRemovedText.text = "dice removed: "+doRemove.diceRemoved.ToString();
        shopVisText.text = "shop visits:  "+shop.shopVisits.ToString();
        moneyEarnedText.text = "money earned:  $"+gameVals.moneyEarned.ToString();
    }
}
