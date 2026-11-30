using UnityEngine;

public class DoTurnEnd : MonoBehaviour
{
    public Items items;
    public UIAnimations animations;

    public void turnEndItems()
    {
        foreach (Item item in items.equipedEnd)
        { items.SendMessage(item.itemFunc); }

        StartCoroutine(animations.playQueue());
    }
}
