using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using Fungus;
using MoreMountains.Feedbacks;

public class UIAnimations : MonoBehaviour
{
    public Flowchart flowchart;
    public Flowchart itemFlowchart;
    public Flowchart abFlowchart;
    public Flowchart endTurnFlowchart;

    public Spells spells;

    public GameObject[] allItemSpots;
    public MMF_Player[] scores;

    float defaultSize = 30f;
    float bbaSize = 30f;
    float bmuSize = 30f;
    float nbaSize = 30f;
    float nmuSize = 30f;
    float moneySize = 30f;
    float totalSize = 30f;

    Gradient gradient;
    GradientColorKey[] colorKey;
    GradientAlphaKey[] alphaKey;

    public List<IEnumerator> animQ = new List<IEnumerator>();
    bool playing = false;

    // void Update() { if (animQ.Count > 0) { StartCoroutine(playQueue()); }}

    public IEnumerator playQueue()
    {
        if (!playing)
        {
            flowchart.ExecuteBlock("lock/screen");
            flowchart.ExecuteBlock("lock/end turn");
            playing = true;

            while (animQ.Count > 0)
            {
                yield return animQ[0];
                animQ.RemoveAt(0);
                yield return wait(0.3f);
            }

            playing = false;


            if (!flowchart.GetBooleanVariable("turnEnded") && !endTurnFlowchart.GetBooleanVariable("endTurn"))
            {
                flowchart.ExecuteBlock("calc/BA new");
                flowchart.ExecuteBlock("unlock/screen");
                flowchart.ExecuteBlock("unlock/end turn");
            }
            else if (!flowchart.GetBooleanVariable("atShop") && !flowchart.GetBooleanVariable("rewards") && !endTurnFlowchart.GetBooleanVariable("endTurn"))
            { 
                flowchart.ExecuteBlock("score and move player"); 
                flowchart.SetBooleanVariable("turnEnded", false); 
                animQ.Add(wait(0f));
            }
        }   
    }


    public IEnumerator wait(float waitTime) 
    { 
        yield return new WaitForSeconds(waitTime); 
        // Debug.Log("Coroutine ended: " + Time.time + " seconds");
    }

    IEnumerator waitABit() { yield return new WaitForEndOfFrame(); }


    public IEnumerator animDie(int dieName, int val, Sprite face, Sprite hover, bool shrunk)
    {
        GameObject die = flowchart.GetGameObjectVariable("d"+dieName);

        die.transform.GetChild(2).gameObject.GetComponent<MMF_Player>().StopFeedbacks();
        // yield return wait(0.1f);
        die.transform.GetChild(3).gameObject.GetComponent<MMF_Player>().PlayFeedbacks();

        yield return wait(0.4f);
        if (shrunk) { spells.player.PlayFeedbacks(); }
        die.GetComponent<Image>().sprite = face; 
        die.transform.GetChild(0).gameObject.GetComponent<Image>().sprite = hover;

        MMF_Player player = die.transform.GetChild(1).gameObject.GetComponent<MMF_Player>();
        MMF_FloatingText floatingText = player.GetFeedbackOfType<MMF_FloatingText>();
        floatingText.Value = "+"+val.ToString();
        player.PlayFeedbacks();

        yield return null;
    }

    public IEnumerator animOfKind(List<int> dieNames)
    {
        foreach (int dieName in dieNames)
        {
            GameObject die = flowchart.GetGameObjectVariable("d"+dieName);
            die.transform.GetChild(7).gameObject.GetComponent<MMF_Player>().PlayFeedbacks();
        }  

        yield return null;
    }

    public IEnumerator animItem(int slot)
    {
        GameObject itemSpot = allItemSpots[slot];
        MMF_Player player = itemSpot.GetComponent<MMF_Player>();
        player.PlayFeedbacks();
        // ParticleSystem particle = itemSpot.gameObject.transform.GetChild(1).GetChild(0).gameObject.GetComponent<ParticleSystem>();
        // particle.Emit(1);
        yield return null;
    }

    public IEnumerator animScore(MMF_Player player, int val, string score)
    {
        MMF_FloatingText floatingText = player.GetFeedbackOfType<MMF_FloatingText>();
        if (val >= 0) { floatingText.Value = "+"+val.ToString(); }
        else          { floatingText.Value = val.ToString(); }

        // gradient = new Gradient();
        // colorKey = new GradientColorKey[2];

        int current = 0;
        if (score == "money")
        {
            current = itemFlowchart.GetIntegerVariable("money");
            itemFlowchart.SetIntegerVariable("money", current + val);
            // colorKey[0].color = Color.yellow;
            // colorKey[0].time = 0.0f;
            // colorKey[1].color = Color.yellow;
            // colorKey[1].time = 1.0f;
        }
        else
        {
            current = flowchart.GetIntegerVariable(score);
            flowchart.SetIntegerVariable(score, current + val);
        }

        // alphaKey = new GradientAlphaKey[2];
        // alphaKey[0].alpha = 1.0f;
        // alphaKey[0].time = 0.0f;
        // alphaKey[1].alpha = 0.38f;
        // alphaKey[1].time = 1.0f;
        // gradient.SetKeys(colorKey, alphaKey);

        // floatingText.ForceColor = true;
        // floatingText.AnimateColorGradient = gradient;

        if (score == "newBAPlus") { updateNBA(); }
        else
        {
            MMF_Player textPlayer = null;
            float sizeMult = 1f;
            if (current > 0) { sizeMult = (float) (current+val)/current; }
            float goalSize = 1f;
            switch (score)
            {
                case "baseBA": 
                    textPlayer = scores[1]; 
                    if      (current+val < 14) { sizeMult = 1f; }
                    else if (current+val < 20) { sizeMult = 1.1f; }
                    goalSize = Mathf.Round(bbaSize * sizeMult * 100)/100.0f;
                    goalSize = Mathf.Max(27f, goalSize);
                    bbaSize = goalSize; break;
                case "baseMU": 
                    textPlayer = scores[2]; 
                    if      (current > 0 && current < 5)  { sizeMult = 1.05f; }
                    else if (current > 0 && current < 10) { sizeMult = 1.1f; }
                    goalSize = Mathf.Round(bmuSize * sizeMult * 100)/(100.0f); 
                    bmuSize = goalSize; break;
                case "newMU": 
                    textPlayer = scores[4]; 
                    if      (current > 0 && current < 5)  { sizeMult = 1.05f; }
                    else if (current > 0 && current < 10) { sizeMult = 1.1f; }
                    goalSize = Mathf.Round(nmuSize * sizeMult * 100)/(100.0f); 
                    nmuSize = goalSize; break;
                case "money": 
                    textPlayer = scores[0]; 
                    goalSize = moneySize; 
                    break; 
            }

            MMF_TMPCountTo countUp = textPlayer.GetFeedbackOfType<MMF_TMPCountTo>();
            countUp.CountFrom = (float) current;
            countUp.CountTo = (float) current + val;

            MMF_TMPFontSize textSize = textPlayer.GetFeedbackOfType<MMF_TMPFontSize>();
            textSize.DestinationFontSize = goalSize;
            textSize.PrepareTargets();

            textPlayer.PlayFeedbacks();
        }

        player.PlayFeedbacks();
        yield return null;
    }


    public void updateNBA()
    {
        MMF_Player textPlayer = scores[3];
        float current = (float) flowchart.GetIntegerVariable("oldNewBA");
        float val = (float) flowchart.GetIntegerVariable("newBA");

        MMF_TMPCountTo countUp = textPlayer.GetFeedbackOfType<MMF_TMPCountTo>();
        countUp.CountFrom = current;
        countUp.CountTo = val;

        MMF_TMPFontSize textSize = textPlayer.GetFeedbackOfType<MMF_TMPFontSize>();
            float mult = 1f;
            if      (current > 0 && val < 14 && val > current) { mult = 1.05f; }
            else if (current > 0 && val < 20 && val > current)  { mult = 1.1f; }
            else if (current > 0 && val < 14)                   { mult = 0.9f; }
            else if (current > 0)                { mult = (float) val/current; }

            int nba = flowchart.GetIntegerVariable("newBA");
            int bba = flowchart.GetIntegerVariable("baseBA");
            nbaSize = Mathf.Round(nbaSize * mult * 100)/100.0f;
            if      (nba == bba) { nbaSize = bbaSize; }
            else if (nba < bba)  { nbaSize = Mathf.Max(26f, nbaSize); }
            else                 { nbaSize = Mathf.Max(bbaSize, nbaSize); }

            textSize.DestinationFontSize = (float) nbaSize;
            textSize.PrepareTargets();

        textPlayer.PlayFeedbacks();
    }

    public void resetScores() // on turn start
    {
        moneySize = 35f;
        bbaSize = defaultSize;
        bmuSize = defaultSize;
        nbaSize = defaultSize;
        nmuSize = defaultSize;
        moneySize = defaultSize;
        totalSize = defaultSize;

        int val = 0;
        int i = 0;
        foreach (MMF_Player textPlayer in scores)
        {
            if (i > 4) { break; }

            switch (i)
            {
                case 0: val = flowchart.GetIntegerVariable("money"); break;
                case 1: val = flowchart.GetIntegerVariable("baseBA"); break;
                case 2: val = flowchart.GetIntegerVariable("baseMU"); break;
                case 3: val = flowchart.GetIntegerVariable("newBA"); break;
                case 4: val = flowchart.GetIntegerVariable("newMU"); break;
            }
            i++;
            
            MMF_TMPCountTo countUp = textPlayer.GetFeedbackOfType<MMF_TMPCountTo>();
            countUp.CountFrom = (float) 0;
            countUp.CountTo = (float) val;
            countUp.Duration = 0.5f;

            MMF_TMPFontSize textSize = textPlayer.GetFeedbackOfType<MMF_TMPFontSize>();
            textSize.DestinationFontSize = (float) defaultSize;
            textSize.Duration = 0.5f;
            textSize.PrepareTargets();

            textPlayer.PlayFeedbacks();
        }
    }



    public IEnumerator totalScore()
    {
        // calc base score
        int bba = flowchart.GetIntegerVariable("baseBA");
        int bmu = flowchart.GetIntegerVariable("baseMU");
        int totalBase = bba * bmu;

        // calc bonus score
        int nba = flowchart.GetIntegerVariable("newBA");
        int nmu = flowchart.GetIntegerVariable("newMU");
        int totalNew = nba * nmu;

        // set the quad down to zero
        for (int i=1; i <= 4; i++)
        {
            MMF_Player textPlayer = scores[i];
            int countFrom = 0;
            switch(i)
            {
                case 1: countFrom = bba; break;
                case 2: countFrom = bmu; break;
                case 3: countFrom = nba; break;
                case 4: countFrom = nmu; break;
            }
            countDownScores(textPlayer, countFrom);
        }

        // increase the score totals
        updateTotals(scores[5], 0, totalBase, false);
        updateTotals(scores[6], 0, totalNew, false);
        yield return wait(1.5f);

        // increase total score
        int totalScore = totalBase + totalNew;

        if (spells.currentSpell == "cat")
        {
            int ntotalBase = (int) Mathf.Floor(totalBase/2);
            int ntotalNew = (int) Mathf.Floor(totalNew/2);

            spells.player.PlayFeedbacks();
            updateTotals(scores[5], totalBase, ntotalBase, false);
            updateTotals(scores[6], totalNew, ntotalNew, false);
            yield return wait(1.5f);

            totalScore = ntotalBase + ntotalNew;
        }

        flowchart.SetIntegerVariable("totalScore", totalScore);
        updateTotals(scores[7], 0, totalScore, true);

        // decrease the score totals
        updateTotals(scores[5], totalBase, 0, false);
        updateTotals(scores[6], totalNew, 0, false);
        yield return wait(2.5f);
    }

    void countDownScores(MMF_Player textPlayer, int countFrom)
    {
        MMF_TMPCountTo countUp = textPlayer.GetFeedbackOfType<MMF_TMPCountTo>();
        countUp.CountFrom = countFrom;
        countUp.CountTo = 0;
        countUp.Duration = 1f;

        MMF_TMPFontSize textSize = textPlayer.GetFeedbackOfType<MMF_TMPFontSize>();
        textSize.DestinationFontSize = 0f;
        textSize.Duration = 1f;
        textSize.PrepareTargets();

        textPlayer.PlayFeedbacks();
    }

    void updateTotals(MMF_Player textPlayer, int countFrom, int countTo, bool total)
    {
        MMF_TMPCountTo countUp = textPlayer.GetFeedbackOfType<MMF_TMPCountTo>();
        countUp.CountFrom = countFrom; 
        countUp.CountTo = countTo;

        MMF_Player shadowPlay = null;
        if (total)
        {
            shadowPlay = textPlayer.transform.parent.GetChild(1).gameObject.GetComponent<MMF_Player>();
            MMF_TMPCountTo shadow = shadowPlay.GetFeedbackOfType<MMF_TMPCountTo>();
            shadow.CountFrom = countFrom;
            shadow.CountTo = countTo;
        }        

        MMF_Scale size = textPlayer.GetFeedbackOfType<MMF_Scale>();
        float scale = 1f;
        float mult = 200f;
        if (total) { mult = 70f; }
        if      (countTo == 0)        { scale = 0f; }
        else if (countTo < countFrom) { scale = (float) countTo/countFrom; }
        else if (countTo > mult)      { scale = (float) countTo/mult; }
        else                          { scale = 1.1f; }
        size.DestinationScale = new Vector3(scale, scale, 1f);

        if (total) { shadowPlay.PlayFeedbacks(); }
        textPlayer.PlayFeedbacks();
    }


    public void setSpeed(float time)
    {
        if (time <= 1) { MMTimeScaleEvent.Reset(); }
        else { MMTimeScaleEvent.Trigger(MMTimeScaleMethods.For, time, 0f, true, 50f, true); }
    }




    public void abilityNotInteract()
    {
        for (int i=1; i <= 3; i++) //CHANGE: if > 3 abilities 
        {
            GameObject abObj = abFlowchart.GetGameObjectVariable("ab"+i);
            abObj.GetComponent<Button>().interactable = false;
            ColorUtility.TryParseHtmlString("#FFFFFF", out Color colour);
            abObj.GetComponent<Image>().color = colour;
        }
    }

    public void abilityInteract(int slot)
    {
        GameObject abObj = abFlowchart.GetGameObjectVariable("ab"+slot);
        abObj.GetComponent<Button>().interactable = true;
        string colourHex = abFlowchart.GetStringVariable("colourAb"+slot);
        ColorUtility.TryParseHtmlString(colourHex, out Color colour);
        abObj.GetComponent<Image>().color = colour;
    }
}
