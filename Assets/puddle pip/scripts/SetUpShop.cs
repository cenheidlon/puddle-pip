using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using Fungus;
using MoreMountains.Feedbacks;

public class SetUpShop : MonoBehaviour
{
    public Flowchart endTurnflowchart;
    public Flowchart itemFlowchart;
    public Flowchart abFlowchart;
    public Sprite tooltip;
    public Sprite transp;
    public Sprite deselected;
    public Sprite selected;
    public AudioSource selectSfx;
    public AudioSource deselectSfx;
    public Image buyPanel;
    public GameObject totalCost;
    public MMF_Player player;
    public TMP_Text robin;
    public TMP_Text cardinal;

    public Abilities abilities;
    public Items items;
    public Colours colours;
    public UIAnimations animations;

    public int numAbilityOpts = 3;
    public int shopVisits = 0;

    Dictionary<string, int> itemCounts = new Dictionary<string, int>() {
        {"numTwoKind", 0}, {"numRR", 0}, {"numLow", 0}, {"numHigh", 0}, {"numEven", 0}, {"numOdd", 0}, {"numMoney", 0}, {"numBase", 0}, {"numNew", 0}, {"numAdd", 0}, {"numSpend", 0}
    };

    Item[] shopItems = new Item[5];
    List<Item> selectedItems;
    int itemCost;
    Ability[] abilityOpts = new Ability[3];


    int itemVisits = 0;

    public void chooseShopItems()
    {
        shopVisits++;
        itemVisits++;
        int visNum = itemVisits % 4;

        switch(visNum)
        {
            case 1: cardinal.text = "Psst kid, want some items?"; break;
            case 2: cardinal.text = "Back for more?"; break;
            case 3: cardinal.text = "Fresh items! Grab 'em while I've got 'em!"; break;
            case 0: cardinal.text = "Ready for more items?"; break;
        }

        selectedItems = new List<Item>();
        itemCost = 0;
        totalCost.GetComponent<TMP_Text>().text = itemCost.ToString();

        for (int i=1; i <= 5; i++)
        {
            ColorUtility.TryParseHtmlString("#e3e3e3", out Color colour);
            itemFlowchart.GetGameObjectVariable("item"+i+"Obj").GetComponent<Image>().color = colour;
        }

        countLoadOut();
        // foreach (KeyValuePair<string, int> counter in itemCounts) { Debug.Log(counter.Key+": "+counter.Value); }

        // get top tags
        int numTags = 6;
        string[] topTags = new string[numTags];
        for (int i=0; i < numTags; i++)
        {
            string keyOfMaxValue = itemCounts.Aggregate((x, y) => x.Value > y.Value ? x : y).Key;
            topTags[i] = keyOfMaxValue;
            itemCounts.Remove(keyOfMaxValue);
        }
        Debug.Log(topTags[0]+", "+topTags[1]+", "+topTags[2]+", "+topTags[3]+", "+topTags[4]+", "+topTags[5]);
        // Debug.Log(topTags[0]+": "+itemCounts[topTags[0]]);
        // Debug.Log(topTags[1]+": "+itemCounts[topTags[1]]);
        // Debug.Log(topTags[2]+": "+itemCounts[topTags[2]]);

        // make a list of all unequipped, unlocked items that have those tags
        List<Item> taggedItems = new List<Item>();
        taggedItems.AddRange(items.genItems);

        foreach (string tag in topTags)
        {
            switch(tag)
            {
                case "numTwoKind":
                    taggedItems.AddRange(items.twoKindItems);
                    break;
                case "numRR":
                    taggedItems.AddRange(items.rrItems);
                    break;
                case "numLow":
                    taggedItems.AddRange(items.lowItems);
                    break;
                case "numHigh":
                    taggedItems.AddRange(items.highItems);
                    break;
                case "numEven":
                    taggedItems.AddRange(items.evenItems);
                    break;
                case "numOdd":
                    taggedItems.AddRange(items.oddItems);
                    break;
                case "numMoney":
                    taggedItems.AddRange(items.moneyItems);
                    break;
                case "numBase":
                    taggedItems.AddRange(items.baseScoreItems);
                    break;
                case "numNew":
                    taggedItems.AddRange(items.newScoreItems);
                    break;
                case "numAdd":
                    taggedItems.AddRange(items.addItems);
                    break;
                case "numSpend":
                    taggedItems.AddRange(items.spendItems);
                    break;
            }
        }
        taggedItems = taggedItems.Distinct().ToList();

        // remove items with ineligible rarities
        int rarityLevel = endTurnflowchart.GetIntegerVariable("rarityLevel");
        List<Item> highRarity = new List<Item>();
        List<Item> currentRarity = new List<Item>();
        List<Item> lowerRarity = new List<Item>();
        List<Item> lowestRarity = new List<Item>();

        foreach (Item item in taggedItems)
        {
            int rarity = item.itemRarity;

            if      (rarity == rarityLevel+1)   { highRarity.Add(item); }
            else if (rarity == rarityLevel)     { currentRarity.Add(item); }
            else if (rarity == rarityLevel-1)   { lowerRarity.Add(item); }
            else if (rarity == rarityLevel-2)   { lowestRarity.Add(item); }
        }
        // Debug.Log("high: "+highRarity.Count);
        // Debug.Log("current: "+currentRarity.Count);
        // Debug.Log("lower: "+lowerRarity.Count);
        // Debug.Log("lowest: "+lowestRarity.Count);

        // make fallback list with all other items of eligible rarity
        List<Item> extraItems = new List<Item>();
        foreach (Item item in items.allItems)
        {
            if (!items.equipedItems.Contains(item) && !taggedItems.Contains(item) && item.itemRarity <= rarityLevel) { extraItems.Add(item); }
        }

        // select five items
        int[] drawnRarities = { Random.Range(1, 101), Random.Range(1, 101), Random.Range(1, 101), Random.Range(1, 101), Random.Range(1, 101)};
        // Debug.Log(drawnRarities[0]+", "+drawnRarities[1]+", "+drawnRarities[2]+", "+drawnRarities[3]+", "+drawnRarities[4]);

        for (int i=0; i < drawnRarities.Length; i++)
        {
            int rarity = drawnRarities[i];
            Item item = new Item();

            if (rarity <= 13 && lowestRarity.Count != 0)
            {
                item = lowestRarity[Random.Range(0, lowestRarity.Count)];
                lowestRarity.Remove(item);
                item.itemCost = 10;
            }
            else if (rarity >= 98 && highRarity.Count != 0)
            {
                item = highRarity[Random.Range(0, highRarity.Count)];
                highRarity.Remove(item);
                item.itemCost = 26;
            }
            else if (rarity > 13 && rarity <= 47 && lowerRarity.Count != 0)
            {
                item = lowerRarity[Random.Range(0, lowerRarity.Count)];
                lowerRarity.Remove(item);
                item.itemCost = 12;
            }
            else if (currentRarity.Count != 0)
            {
                item = currentRarity[Random.Range(0, currentRarity.Count)];
                currentRarity.Remove(item);
                item.itemCost = 12;
            }
            else 
            {
                item = extraItems[Random.Range(0, extraItems.Count)];
                extraItems.Remove(item);
                if (item.itemRarity < rarityLevel - 2)  { item.itemCost = 8; }
                if (item.itemRarity == rarityLevel - 2) { item.itemCost = 10; }
                else                                    { item.itemCost = 12; }
            }

            setItemShop(item, i+1);
        }
    }

    public void setItemShop(Item item, int itemSlot)
    {
        shopItems[itemSlot-1] = item;

        GameObject itemObj = itemFlowchart.GetGameObjectVariable("item"+itemSlot+"Obj");

        itemObj.transform.GetChild(0).gameObject.GetComponent<Image>().sprite = item.itemImg;
        itemObj.transform.GetChild(1).GetChild(0).gameObject.GetComponent<TMP_Text>().text = item.itemCost.ToString();
        itemObj.transform.GetChild(3).GetChild(0).gameObject.GetComponent<TMP_Text>().text = item.itemName;
        itemObj.transform.GetChild(3).GetChild(1).gameObject.GetComponent<TMP_Text>().text = item.itemDesc;
    }

    public void toggleShopItem(int itemSlot)
    {
        Item item = shopItems[itemSlot-1];
        GameObject itemObj = itemFlowchart.GetGameObjectVariable("item"+itemSlot+"Obj");
        MMF_Player costPlayer = totalCost.GetComponent<MMF_Player>();
        MMF_TMPCountTo costCount = costPlayer.GetFeedbackOfType<MMF_TMPCountTo>();
        costCount.CountFrom = (float) itemCost;

        if (selectedItems.Contains(item))
        {
            selectedItems.Remove(item);
            itemCost -= item.itemCost;
            ColorUtility.TryParseHtmlString("#e3e3e3", out Color colour);
            itemObj.GetComponent<Image>().color = colour;
            itemObj.transform.GetChild(1).gameObject.GetComponent<Image>().sprite = deselected;
            deselectSfx.Play();
        }
        else
        {
            selectedItems.Add(item);
            itemCost += item.itemCost;
            ColorUtility.TryParseHtmlString("#58bb7b", out Color colour);
            itemObj.GetComponent<Image>().color = colour;
            itemObj.transform.GetChild(1).gameObject.GetComponent<Image>().sprite = selected;
            selectSfx.Play();
        }

        costCount.CountTo = (float) itemCost;
        costPlayer.PlayFeedbacks();
    }

    // public void setItemExamine()
    // {
    //     int itemNum = itemFlowchart.GetIntegerVariable("selectedItem")-1;
    //     Item item = shopItems[itemNum];

    //     GameObject examObj = itemFlowchart.GetGameObjectVariable("examPanel");
    //     GameObject imgObj = examObj.transform.GetChild(0).gameObject;
    //     imgObj.GetComponent<Image>().sprite = item.itemImg;

    //     TextAdapter textAdapter = new TextAdapter();
    //     textAdapter.InitFromGameObject(examObj.transform.GetChild(1).gameObject);
    //     textAdapter.Text = item.itemName;

    //     textAdapter.InitFromGameObject(examObj.transform.GetChild(2).gameObject);
    //     textAdapter.Text = item.itemDesc;

    //     textAdapter.InitFromGameObject(examObj.transform.GetChild(3).GetChild(0).gameObject);
    //     textAdapter.Text = item.itemCost.ToString();
    // }

    int numBuys = 0;

    public void buyItem()
    {
        int currentMoney = itemFlowchart.GetIntegerVariable("money");

        if (itemCost == 0) { return; }
        else if (itemCost <= currentMoney)
        {
            StartCoroutine(animations.animScore(player, -1 * itemCost, "money"));
            MMF_Player costPlayer = totalCost.GetComponent<MMF_Player>();
            MMF_TMPCountTo costCount = costPlayer.GetFeedbackOfType<MMF_TMPCountTo>();
            costCount.CountFrom = (float) itemCost;
            itemCost = 0;
            costCount.CountTo = (float) itemCost;
            costPlayer.PlayFeedbacks();

            numBuys++;
            int visNum = numBuys % 4;
            switch(visNum)
            {
                case 1: cardinal.text = "Thanks for your purchase!"; break;
                case 2: cardinal.text = "Buy more soon!"; break;
                case 3: cardinal.text = "Anything else you'd like?"; break;
                case 0: cardinal.text = "This is why you're my favourite customer!"; break;
            }
            cardinal.gameObject.transform.parent.gameObject.GetComponent<MMF_Player>().PlayFeedbacks();
            

            foreach (Item item in selectedItems)
            {
                items.equipItem(item);

                // remove item from shop
                int index = System.Array.IndexOf(shopItems, item)+1;
                GameObject itemObj = itemFlowchart.GetGameObjectVariable("item"+index+"Obj");
                ColorUtility.TryParseHtmlString("#ffffff", out Color colour);
                itemObj.GetComponent<Image>().color = colour;
                itemObj.GetComponent<Button>().interactable = false;
                itemObj.transform.GetChild(0).gameObject.GetComponent<Image>().sprite = transp;
                itemObj.transform.GetChild(1).gameObject.SetActive(false);
                itemObj.transform.GetChild(3).gameObject.GetComponent<Image>().sprite = transp;
                itemObj.transform.GetChild(3).GetChild(0).gameObject.GetComponent<TMP_Text>().text = "";
                itemObj.transform.GetChild(3).GetChild(1).gameObject.GetComponent<TMP_Text>().text = "";
            }

            selectedItems = new List<Item>();
        }
    }

    public void buyTray(bool hovered)
    {   
        if (hovered)
        { 
            ColorUtility.TryParseHtmlString("#3a8f7d", out Color colour);
            buyPanel.color = colour;
        }
        else 
        {
            ColorUtility.TryParseHtmlString("#499f68", out Color colour);
            buyPanel.color = colour;
        }
    }


    int abilityVisits = 0;

    public void chooseAbilities()
    {
        shopVisits++;
        abilityVisits++;
        int visNum = abilityVisits % 4;

        switch(visNum)
        {
            case 1: robin.text = "Want an ability? They're free!"; break;
            case 2: robin.text = "Watch out, you've only got space for three abilities!"; break;
            case 3: robin.text = "Welcome back!"; break;
            case 0: robin.text = "Considering swapping an ability?"; break;
        }


        //TO ADD: item that gives extra ability opt
        if (numAbilityOpts == 4)
        {
            // activate fourth shop slot
        }
        
        //TO ADD: better ability shop algorithm
        int rarityLevel = Mathf.Min(endTurnflowchart.GetIntegerVariable("rarityLevel"), 5);

        List<Ability> allAbilities = abilities.unlockedAbilities;
        allAbilities.RemoveAll(i => abilities.abilitiesEquiped.Contains(i));

        List<Ability> shopOpts = new List<Ability>();
        foreach (Ability ability in allAbilities)
        { if (ability.abilityRarity == rarityLevel) { shopOpts.Add(ability); } }

        for (int i=1; i <= numAbilityOpts; i++)
        {
            Ability ability = shopOpts[Random.Range(0, shopOpts.Count)];
            setAbilityShop(ability, i);
            shopOpts.Remove(ability);
        }
    }

    public void setAbilityShop(Ability ability, int abSlot)
    {
        abilityOpts[abSlot-1] = ability;
        GameObject abObj = abFlowchart.GetGameObjectVariable("abObj"+abSlot);
        GameObject abName = abObj.transform.GetChild(1).gameObject;

        string colourHex;
            if (ability.abilityTags.Contains("RR")) 
                 { colourHex = colours.rr; }
            else if (ability.abilityTags.Contains("mutate")) 
                 { colourHex = colours.mute; }
            else if (ability.abilityTags.Contains("add"))
                 { colourHex = colours.add; }
            else if (ability.abilityTags.Contains("score")) 
                 { colourHex = colours.score; }
            else { colourHex = colours.misc; }
        ColorUtility.TryParseHtmlString(colourHex, out Color colour); 
        abName.GetComponent<Image>().color = colour;
        
        abName.transform.GetChild(0).gameObject.GetComponent<TMP_Text>().text = ability.abilityName;

        abObj.transform.GetChild(0).GetChild(0).gameObject.GetComponent<TMP_Text>().text = ability.abilityDesc;
    }

    public void getAbility()
    {
        int abNum = abFlowchart.GetIntegerVariable("selectedAb")-1;
        Ability ability = abilityOpts[abNum];

        int abSlot = abFlowchart.GetIntegerVariable("selectedSlot");
        abilities.equipAbility(ability, abSlot);
    }




    public void countLoadOut()
    {
        // count items
        itemCounts["numTwoKind"] = items.equipedTwoKind.Count + items.equiped2K.Count;
        itemCounts["numRR"] = items.equipedRR.Count + items.equipedRoll.Count;
        itemCounts["numLow"] = items.equiped1.Count + items.equiped2.Count + items.equiped3.Count + items.equipedAllLow.Count;
        itemCounts["numHigh"] = items.equiped4.Count + items.equiped5.Count + items.equiped6.Count + items.equipedAllHigh.Count;
        itemCounts["numEven"] = items.equipedEven.Count;
        itemCounts["numOdd"] = items.equipedOdd.Count;
        itemCounts["numMoney"] = items.equipedPaid.Count + items.equipedMoney.Count;
        itemCounts["numAdd"] = items.equipedAdd.Count;
        itemCounts["numSpend"] = items.equipedSpend.Count;

        int numBase = items.equipedBBA.Count + items.equipedBMU.Count;
        itemCounts["numBase"] = halfCount(numBase);

        int numNew = items.equipedNBA.Count + items.equipedNMU.Count;
        itemCounts["numNew"] = halfCount(numNew);

        if (items.equiped1.Contains(items.rollLowGetPaid1)) 
            { itemCounts["numLow"] -= 2; }


        // count abilities
        string[] currentAbNames = {abFlowchart.GetStringVariable("ab1Name"), abFlowchart.GetStringVariable("ab2Name"), abFlowchart.GetStringVariable("ab3Name")};
        Ability[] currentAbilities = new Ability[3];
        //CHECK: if more abilities, need to adjust the above

        foreach (Ability ab in abilities.allAbilities)
        {
            for (int i=0; i < 3; i++)
            {
                if (ab.abilityId == currentAbNames[i])
                { currentAbilities[i] = ab; }
            }
        }

        foreach (Ability ability in currentAbilities)
        {
            if (ability == null) { break; }
            if (ability.abilityTags.Contains("two kind")) 
                    { itemCounts["numTwoKind"] += 1; }
            if (ability.abilityTags.Contains("RR") || ability.abilityTags.Contains("roll"))
                    { itemCounts["numRR"] += 1; }
            if (ability.abilityTags.Contains("$"))
                    { itemCounts["numMoney"] += 1; }
            if (ability.abilityTags.Contains("add"))
                    { itemCounts["numAdd"] += 1; }
            if (ability.abilityTags.Contains("spend"))
                    { itemCounts["numSpend"] += 1; }
        }
    }

    public int halfCount(int num)
    {
        if (num%2 == 0) { return num/2;}
        else { return (num+1)/2;}
    }

    void Start() 
    {
        numAbilityOpts = 3;
        // hide fourth ability shop opt slot 
    }
}
