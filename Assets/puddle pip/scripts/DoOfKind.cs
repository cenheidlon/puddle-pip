using UnityEngine;
using System.Collections.Generic;

public class DoOfKind : MonoBehaviour
{
    public Items items;
    public UIAnimations anim; 

    public void sevenKind(int d1, int d2, int d3, int d4, int d5, int d6, int d7, bool passOn)
    {
        if (passOn)
        {
            fourKind(d1, d2, d3, d4,             false);
            fourKind(d1, d2, d3,     d5,         false);
            fourKind(d1, d2, d3,         d6,     false);
            fourKind(d1, d2, d3,             d7, false);
            fourKind(d1, d2,     d4, d5,         false);
            fourKind(d1, d2,     d4,     d6,     false);
            fourKind(d1, d2,     d4,         d7, false);
            fourKind(d1, d2,         d5, d6,     false);
            fourKind(d1, d2,         d5,     d7, false);
            fourKind(d1, d2,             d6, d7, false);
            fourKind(d1,     d3, d4, d5,         false);
            fourKind(d1,     d3, d4,     d6,     false);
            fourKind(d1,     d3, d4,         d7, false);
            fourKind(d1,     d3,     d5, d6,     false);
            fourKind(d1,     d3,     d5,     d7, false);
            fourKind(d1,     d3,         d6, d7, false);
            fourKind(d1,         d4, d5, d6,     false);
            fourKind(d1,         d4, d5,     d7, false);
            fourKind(d1,         d4,     d6, d7, false);
            fourKind(d1,             d5, d6, d7, false);
            fourKind(    d2, d3, d4, d5,         false);
            fourKind(    d2, d3, d4,     d6,     false);
            fourKind(    d2, d3, d4,         d7, false);
            fourKind(    d2, d3,     d5, d6,     false);
            fourKind(    d2, d3,     d5,     d7, false);
            fourKind(    d2, d3,         d6, d7, false);
            fourKind(    d2,     d4, d5, d6,     false);
            fourKind(    d2,     d4, d5,     d7, false);
            fourKind(    d2,     d4,     d6, d7, false);
            fourKind(    d2,         d5, d6, d7, false);
            fourKind(        d3, d4, d5, d6,     false);
            fourKind(        d3, d4, d5,     d7, false);
            fourKind(        d3, d4,     d6, d7, false);
            fourKind(        d3,     d5, d6, d7, false);
            fourKind(            d4, d5, d6, d7, false);
            threeKind(d1, d2, d3, false);
            threeKind(d1, d2, d4, false);
            threeKind(d1, d2, d5, false);
            threeKind(d1, d2, d6, false);
            threeKind(d1, d2, d7, false);
            threeKind(d1, d3, d4, false);
            threeKind(d1, d3, d5, false);
            threeKind(d1, d3, d6, false);
            threeKind(d1, d3, d7, false);
            threeKind(d1, d4, d5, false);
            threeKind(d1, d4, d6, false);
            threeKind(d1, d4, d7, false);
            threeKind(d1, d5, d6, false);
            threeKind(d1, d5, d7, false);
            threeKind(d1, d6, d7, false);
            threeKind(d2, d3, d4, false);
            threeKind(d2, d3, d5, false);
            threeKind(d2, d3, d6, false);
            threeKind(d2, d3, d7, false);
            threeKind(d2, d4, d5, false);
            threeKind(d2, d4, d6, false);
            threeKind(d2, d4, d7, false);
            threeKind(d2, d5, d6, false);
            threeKind(d2, d5, d7, false);
            threeKind(d2, d6, d7, false);
            threeKind(d3, d4, d5, false);
            threeKind(d3, d4, d6, false);
            threeKind(d3, d4, d7, false);
            threeKind(d3, d5, d6, false);
            threeKind(d3, d5, d7, false);
            threeKind(d3, d6, d7, false);
            threeKind(d4, d5, d6, false);
            threeKind(d4, d5, d7, false);
            threeKind(d4, d6, d7, false);
            threeKind(d5, d6, d7, false);
            twoKind(d1, d2);
            twoKind(d1, d3);
            twoKind(d1, d4);
            twoKind(d1, d5);
            twoKind(d1, d6);
            twoKind(d1, d7);
            twoKind(d2, d3);
            twoKind(d2, d4);
            twoKind(d2, d5);
            twoKind(d2, d6);
            twoKind(d2, d7);
            twoKind(d3, d4);
            twoKind(d3, d5);
            twoKind(d3, d6);
            twoKind(d3, d7);
            twoKind(d4, d5);
            twoKind(d4, d6);
            twoKind(d4, d7);
            twoKind(d5, d6);
            twoKind(d5, d7);
            twoKind(d6, d7);
        } 
    }

    public void sixKind(int d1, int d2, int d3, int d4, int d5, int d6, bool passOn)
    {
        if (passOn)
        {
            fourKind(d1, d2, d3, d4,         false);
            fourKind(d1, d2, d3,     d5,     false);
            fourKind(d1, d2, d3,         d6, false);
            fourKind(d1, d2,     d4, d5,     false);
            fourKind(d1, d2,     d4,     d6, false);
            fourKind(d1, d2,         d5, d6, false);
            fourKind(d1,     d3, d4, d5,     false);
            fourKind(d1,     d3, d4,     d6, false);
            fourKind(d1,     d3,     d5, d6, false);
            fourKind(d1,         d4, d5, d6, false);
            fourKind(    d2, d3, d4, d5,     false);
            fourKind(    d2,     d4, d5, d6, false);
            fourKind(    d2, d3,     d5, d6, false);
            fourKind(    d2, d3, d4,     d6, false);
            fourKind(        d3, d4, d5, d6, false);
            threeKind(d1, d2, d3, false);
            threeKind(d1, d2, d4, false);
            threeKind(d1, d2, d5, false);
            threeKind(d1, d2, d6, false);
            threeKind(d1, d3, d4, false);
            threeKind(d1, d3, d5, false);
            threeKind(d1, d3, d6, false);
            threeKind(d1, d4, d5, false);
            threeKind(d1, d4, d6, false);
            threeKind(d1, d5, d6, false);
            threeKind(d2, d3, d4, false);
            threeKind(d2, d3, d5, false);
            threeKind(d2, d3, d6, false);
            threeKind(d2, d4, d5, false);
            threeKind(d2, d4, d6, false);
            threeKind(d2, d5, d6, false);
            threeKind(d3, d4, d5, false);
            threeKind(d3, d4, d6, false);
            threeKind(d3, d5, d6, false);
            threeKind(d4, d5, d6, false);
            twoKind(d1, d2);
            twoKind(d1, d3);
            twoKind(d1, d4);
            twoKind(d1, d5);
            twoKind(d1, d6);
            twoKind(d2, d3);
            twoKind(d2, d4);
            twoKind(d2, d5);
            twoKind(d2, d6);
            twoKind(d3, d4);
            twoKind(d3, d5);
            twoKind(d3, d6);
            twoKind(d4, d5);
            twoKind(d4, d6);
            twoKind(d5, d6);
        } 
    }

    public void fiveKind(int d1, int d2, int d3, int d4, int d5, bool passOn)
    {
        if (passOn)
        {
            fourKind(d1, d2, d3, d4,     false);
            fourKind(d1,     d3, d4, d5, false);
            fourKind(d1, d2,     d4, d5, false);
            fourKind(d1, d2, d3,     d5, false);
            fourKind(    d2, d3, d4, d5, false);
            threeKind(d1, d2, d3, false);
            threeKind(d1, d2, d4, false);
            threeKind(d1, d2, d5, false);
            threeKind(d1, d3, d4, false);
            threeKind(d1, d3, d5, false);
            threeKind(d1, d4, d5, false);
            threeKind(d2, d3, d4, false);
            threeKind(d2, d3, d5, false);
            threeKind(d2, d4, d5, false);
            threeKind(d3, d4, d5, false);
            twoKind(d1, d2);
            twoKind(d1, d3);
            twoKind(d1, d4);
            twoKind(d1, d5);
            twoKind(d2, d3);
            twoKind(d2, d4);
            twoKind(d2, d5);
            twoKind(d3, d4);
            twoKind(d3, d5);
            twoKind(d4, d5);
        } 
    }

    public void fourKind(int d1, int d2, int d3, int d4, bool passOn)
    {
        if (passOn)
        {
            threeKind(d1, d2, d3, false);
            threeKind(d1, d3, d4, false);
            threeKind(d1, d2, d4, false);
            threeKind(d2, d3, d4, false);
            twoKind(d1, d2);
            twoKind(d1, d3);
            twoKind(d1, d4);
            twoKind(d2, d3);
            twoKind(d2, d4);
            twoKind(d3, d4);
        } 

        // activate items
        foreach (Item item in items.equipedFourKind)
        {
            items.SendMessage(item.itemFunc);
        }
    }

    public void threeKind(int d1, int d2, int d3, bool passOn)
    {
        if (passOn)
        {
            twoKind(d1, d2);
            twoKind(d1, d3);
            twoKind(d2, d3);
        }

        // activate items
        foreach (Item item in items.equipedThreeKind)
        {
            items.SendMessage(item.itemFunc);
        }
    }

    public void twoKind(int d1, int d2)
    {
        foreach (Item item in items.equipedTwoKind)
        {
            anim.animQ.Add(anim.animOfKind(new List<int>() {d1, d2}));
            items.SendMessage(item.itemFunc);
        }
    }
}
