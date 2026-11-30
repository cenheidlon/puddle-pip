using UnityEngine;

public class DoReroll : MonoBehaviour
{
    public Items items;

    public void rerollHappened(int numTimes)
    {
        for (int i = 0; i < numTimes; i++)
        {
            foreach (Item item in items.equipedRR)
            { items.SendMessage(item.itemFunc); }
        }
    }
}
