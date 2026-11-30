using UnityEngine;

public class DoTurnStart : MonoBehaviour
{
    public Items items;

    public void turnStartItems()
    {
        items.inTurn = true;
        foreach (Item item in items.equipedStart)
        {
            items.SendMessage(item.itemFunc);
        }
    }

    public void countdownItems()
    {
        items.inTurn = false;
        foreach (Item item in items.equipedCount)
        {
            items.SendMessage(item.itemFunc);
        }
    }
}
