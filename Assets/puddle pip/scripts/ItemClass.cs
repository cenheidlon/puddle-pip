using UnityEngine;
using System.Collections.Generic;

[System.Serializable]
public class Item
{
    public string itemID;
    public string itemName;
    public string itemDesc;
    public Sprite itemImg;
    public int itemRarity;
    public List<string> itemTags;
    public bool isUnlocked = false;
    public int itemCost = 10;
    public string itemFunc;
    public int itemSpot;

    // everything
    public Item(
        string id, string name, string desc, int rarity,
        List<string> tags, int cost,
        string func
        )
    {
        itemID = id;
        itemName = name;
        itemDesc = desc;
        itemRarity = rarity;
        itemTags = tags;
        itemCost = cost;
        itemFunc = func;
    }

    // use default cost
    public Item(
        string id, string name, string desc, int rarity,
        List<string> tags, string func
        )
    {
        itemID = id;
        itemName = name;
        itemDesc = desc;
        itemRarity = rarity;
        itemTags = tags;
        itemFunc = func;
    }

    // default cost, no desc
    public Item(
        string id, string name, int rarity,
        List<string> tags, string func
        )
    {
        itemID = id;
        itemName = name;
        itemRarity = rarity;
        itemTags = tags;
        itemFunc = func;
    }

    // id & func only
    public Item(string id, string func)
    {
        itemID = id;
        itemFunc = func;
    }

    public Item() {;}
}