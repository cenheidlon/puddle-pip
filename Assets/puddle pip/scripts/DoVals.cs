using UnityEngine;
using System.Collections.Generic;

public class DoVals : MonoBehaviour
{
    public Items items;
    public UIAnimations anim; 

    public void rolledVal(int name, int val)
    {
        switch(val)
        {
            case 1:
                foreach (Item item in items.equiped1)
                {
                    anim.animQ.Add(anim.animOfKind(new List<int>() {name}));
                    items.SendMessage(item.itemFunc);
                }
                break;

            case 2:
                foreach (Item item in items.equiped2)
                {
                    anim.animQ.Add(anim.animOfKind(new List<int>() {name}));
                    items.SendMessage(item.itemFunc);
                }
                break;

            case 3:
                foreach (Item item in items.equiped3)
                {
                    anim.animQ.Add(anim.animOfKind(new List<int>() {name}));
                    items.SendMessage(item.itemFunc);
                }
                break;

            case 4:
                foreach (Item item in items.equiped4)
                {
                    anim.animQ.Add(anim.animOfKind(new List<int>() {name}));
                    items.SendMessage(item.itemFunc);
                }
                break;

            case 5:
                foreach (Item item in items.equiped5)
                {
                    anim.animQ.Add(anim.animOfKind(new List<int>() {name}));
                    items.SendMessage(item.itemFunc);
                }
                break;

            case 6:
                foreach (Item item in items.equiped6)
                {
                    anim.animQ.Add(anim.animOfKind(new List<int>() {name}));
                    items.SendMessage(item.itemFunc);
                }
                break;
        }
    }

    public void rolledEven(int die)
    {
       foreach (Item item in items.equipedEven)
        {
            anim.animQ.Add(anim.animOfKind(new List<int>() {die}));
            items.SendMessage(item.itemFunc);
        } 
    }

    public void rolledOdd(int die)
    {
       foreach (Item item in items.equipedOdd)
        {
            anim.animQ.Add(anim.animOfKind(new List<int>() {die}));
            items.SendMessage(item.itemFunc);
        } 
    }

    public void rolledAllLow()
    {
        foreach (Item item in items.equipedAllLow)
        {
            items.SendMessage(item.itemFunc);
        }
    }

    public void rolledAllHigh()
    {
        foreach (Item item in items.equipedAllHigh)
        {
            items.SendMessage(item.itemFunc);
        }
    }
}
