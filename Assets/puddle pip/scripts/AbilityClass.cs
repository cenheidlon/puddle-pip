using UnityEngine;
using System.Collections.Generic;

[System.Serializable]
public class Ability
{
    public string abilityId;
    public string abilityName;
    public string abilityDesc;
    public Sprite abilityImg;
    public int abilityRarity;
    public List<string> abilityTags;
    public bool isUnlocked = false;
    public bool costsDie = false;
    public int dieToSelect = 0;
    public string abilityFunc;

    // everything
    public Ability(
        string id, string name, int rarity,
        List<string> tags, bool needsDie, int diceNeeded, 
        string func
        )
    {
        abilityId = id;
        abilityName = name;
        abilityRarity = rarity;
        abilityTags = tags;
        costsDie = needsDie;
        dieToSelect = diceNeeded;
        abilityFunc = func;
    }

    // doesn't cost die, doesn't select dice
    public Ability(
        string id, string name, int rarity,
        List<string> tags, string func
        )
    {
        abilityId = id;
        abilityName = name;
        abilityRarity = rarity;
        abilityTags = tags;
        abilityFunc = func;
    }

    // doesn't cost die, DOES select dice
    public Ability(
        string id, string name, int rarity,
        List<string> tags, int diceNeeded, string func
        )
    {
        abilityId = id;
        abilityName = name;
        abilityRarity = rarity;
        abilityTags = tags;
        dieToSelect = diceNeeded;
        abilityFunc = func;
    }

    // DOES cost die, doesn't select dice
    public Ability(
        string id, string name, int rarity,
        List<string> tags, bool needsDie, string func
        )
    {
        abilityId = id;
        abilityName = name;
        abilityRarity = rarity;
        abilityTags = tags;
        costsDie = needsDie;
        abilityFunc = func;
    }

    public Ability() {;}
}