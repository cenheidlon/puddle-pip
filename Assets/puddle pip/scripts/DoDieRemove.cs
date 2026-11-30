using UnityEngine;

public class DoDieRemove : MonoBehaviour
{
    public Items items;
    public int diceRemoved = 0;

    public void spendHappened()
    {
        foreach (Item item in items.equipedSpend)
        { items.SendMessage(item.itemFunc); }

        diceRemoved++;
    }

    void Start() { diceRemoved = 0; }
}
