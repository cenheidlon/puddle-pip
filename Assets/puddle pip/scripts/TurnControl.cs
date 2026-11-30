using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using Fungus;
using MoreMountains.Feedbacks;

public class TurnControl : MonoBehaviour
{
    public Flowchart flowchart;
    public Flowchart endTurnFlowchart;
    public Flowchart summaryFlowchart;

    public Spells spells;
    public Colours colours;

    public GameObject prefabSpoke;
    public Transform parentSpoke;
    public GameObject player;
    public GameObject witch;
    public TMP_Text roundText;
    public Sprite[] pip;
    public Sprite[] sheep;
    public Sprite[] sheepRun;

    public int mostDistance = 0;
    public bool roundOver = false;

    MMF_Player pPlayer;
    MMF_Player wPlayer;
    MMF_Position wPos;

    int[] positions = new int[50];
    Vector3 leavePos;
    Vector3[] spokePos = new Vector3[50];
    float chrHeight = 49.5f;

    List<GameObject> allSpokeObjs;
    List<Vector3> allSpokes;
    List<int> currentSeq;

    List<int> seq11 = new List<int>() {
        0,   90,  115,  140,  170,  205,  250,  300,  360,  430,  500};
    List<int> seq12 = new List<int>() {
        0,  200,  300,  380,  440,  500,  550,  580,  610,  650};
    List<int> seq13 = new List<int>() {
        0,  350,  520,  670,  810,  920, 1010, 1060, 1170};
    List<int> seq14 = new List<int>() {
        0,  500,  570,  675,  815,  990, 1200, 1445};
    List<int> seq15 = new List<int>() {
        0,  700,  780,  900, 1060, 1260, 1500};
    List<int> nosSeq = new List<int>() {
        0, 1190, 1330, 1550, 1800, 2140, 2550};

    public void movePlayer()
    {
        int distance = endTurnFlowchart.GetIntegerVariable("totalScore");
        if (distance > mostDistance) { mostDistance = distance; }

        int playerPos = endTurnFlowchart.GetIntegerVariable("playerPos");
        int witchPos = endTurnFlowchart.GetIntegerVariable("witchPos");

        MMF_Position pPos = pPlayer.GetFeedbackOfType<MMF_Position>();
        pPos.DestinationPosition = closestPos(playerPos) + new Vector3(0, chrHeight, 0);
        // player.transform.localPosition = closestPos(playerPos);

        if (playerPos >= witchPos)
        {
            // witch is caught and breaks free
            roundOver = true;

            // check if game won or show round end rewards
            int currentRound = endTurnFlowchart.GetIntegerVariable("currentRound");
            int currentAct = endTurnFlowchart.GetIntegerVariable("currentAct");

            if (currentRound == 5) //(currentAct == 3)
            {
                Debug.Log("GAME WON !!!");
                summaryFlowchart.ExecuteBlock("start/summary");
                summaryFlowchart.ExecuteBlock("show/win");
                // end game: WON -> move to summary screen
            }
            else { endTurnFlowchart.ExecuteBlock("show/round won panel"); }
        }

        // if (witch.transform.localPosition.x - player.transform.localPosition.x <= 250 && witch.transform.localPosition.y < 100)
        // {
        //     wPos.DestinationPosition = witch.transform.localPosition + new Vector3(0, 100, 0);
        //     wPlayer.PlayFeedbacks();
        // }
        // // { witch.transform.localPosition += new Vector3(0, 100, 0); }

        StartCoroutine("movePip");
    }

    IEnumerator movePip()
    {
        pPlayer.PlayFeedbacks();
        player.GetComponent<Image>().sprite = pip[1];
        yield return new WaitForSeconds(0.2f);
        player.GetComponent<Image>().sprite = pip[0];
        yield return new WaitForSeconds(0.2f);
        player.GetComponent<Image>().sprite = pip[1];
        yield return new WaitForSeconds(0.2f);
        player.GetComponent<Image>().sprite = pip[0];
    }

    public IEnumerator moveWitch()
    {
        nextTurn();

        int turn = endTurnFlowchart.GetIntegerVariable("currentTurn");
        int turnsRemaining = endTurnFlowchart.GetIntegerVariable("turnsRemaining"); 
        int currentRound = endTurnFlowchart.GetIntegerVariable("currentRound");
        Vector3 destination = witch.transform.localPosition;

        if (roundOver)
        {
            // sheep is caught (doesn't move)
            //TO ADD: sheep caught animation
            // yield return null;
        }
        else if (turnsRemaining == 0)
        {
            // sheep escapes
            destination = leavePos;
            wPlayer.PlayFeedbacks();
            uncolourSpoke(allSpokeObjs[turn-1]);

            // end game: LOST -> move to summary screen
            Debug.Log("GAME LOST :(");
            summaryFlowchart.ExecuteBlock("start/summary");
            summaryFlowchart.ExecuteBlock("show/loss");
            // yield return null;
        }
        else
        {
            // move witch forward
            endTurnFlowchart.SetIntegerVariable("witchPos", currentSeq[turn]);

            destination = allSpokes[turn] + new Vector3(0, 105, 0);
            // if (witch.transform.localPosition.x - player.transform.localPosition.x <= 250) { destination += new Vector3(0f, 100f, 0f); }

            wPos.DestinationPosition = destination;
            wPlayer.PlayFeedbacks(); 

            ColorUtility.TryParseHtmlString(colours.red, out Color colour);
            allSpokeObjs[turn].GetComponent<Image>().color = colour;
            allSpokeObjs[turn].transform.GetChild(0).gameObject.GetComponent<Image>().color = colour;
            uncolourSpoke(allSpokeObjs[turn-1]);

            witch.GetComponent<Image>().sprite = sheepRun[currentRound-1];
            yield return new WaitForSeconds(0.2f);
            witch.GetComponent<Image>().sprite = sheep[currentRound-1];
            yield return new WaitForSeconds(0.2f);
            witch.GetComponent<Image>().sprite = sheepRun[currentRound-1];
            yield return new WaitForSeconds(0.2f);
            witch.GetComponent<Image>().sprite = sheep[currentRound-1];

            if (endTurnFlowchart.GetIntegerVariable("playerPos") > 0 && 
                !endTurnFlowchart.GetBooleanVariable("atShop"))
            {
                yield return new WaitForSeconds(0.5f);
                endTurnFlowchart.ExecuteBlock("show/end turn panel"); 
            }
            else if (endTurnFlowchart.GetBooleanVariable("atShop") || endTurnFlowchart.GetBooleanVariable("gameStart"))
            { flowchart.ExecuteBlock("turn start"); }
        }
    }

    void uncolourSpoke(GameObject spoke)
    {
        ColorUtility.TryParseHtmlString(colours.white, out Color colour); 
        spoke.GetComponent<Image>().color = colour;
        spoke.transform.GetChild(0).gameObject.GetComponent<Image>().color = colour;
    }

    void nextTurn()
    {
        endTurnFlowchart.SetIntegerVariable("currentTurn", 
            endTurnFlowchart.GetIntegerVariable("currentTurn")+1);
        endTurnFlowchart.SetIntegerVariable("turnsRemaining", 
            endTurnFlowchart.GetIntegerVariable("turnsRemaining")-1);
    }

    public void setUpNextRound()
    {
        int currentRound = endTurnFlowchart.GetIntegerVariable("currentRound");
        int currentAct = endTurnFlowchart.GetIntegerVariable("currentAct");

        if (currentRound == 4) { spells.chooseSpell(); }
        else                   { spells.resetSpells(); }

        if (currentRound == 5) { setUpTimeline(1, currentAct+1); }
        else                   { setUpTimeline(currentRound+1, currentAct); }
    }

    void setUpTimeline(int currentRound, int currentAct)
    {
        currentSeq = new List<int>();
        
        switch(currentAct)
        {
            case 1: 
            switch(currentRound)
            {
                case 1: currentSeq = seq11; break; 
                case 2: currentSeq = seq12; break;
                case 3: 
                    currentSeq = seq13;
                    endTurnFlowchart.SetIntegerVariable("rarityLevel", 2);
                    break;
                case 4: currentSeq = seq14; break;
                case 5: 
                    currentSeq = seq15; 
                    if (spells.currentSpell == "no2")
                    {
                        currentSeq = nosSeq;
                        spells.player.PlayFeedbacks();
                    }
                    break;
                // case 6: currentSeq = seq16; break;
            }
            break;

            case 2: 
            // switch(currentRound)
            // {
                // case 1:
                //     currentSeq = seq21;
                //     flowchart.SetIntegerVariable("currentDice", 5);
                //     endTurnFlowchart.SetIntegerVariable("rarityLevel", 3);
                //     break; 
                // case 2: currentSeq = seq22; break;
                // case 3: currentSeq = seq23; break;
                // case 4: currentSeq = seq24; break;
                // case 5: currentSeq = seq25; break;
                // case 6: currentSeq = seq26; break;
            // }
            break;

            case 3: 
            // switch(currentRound)
            // {
                // case 1:
                //     currentSeq = seq31;
                //     flowchart.SetIntegerVariable("currentDice", 6);
                //     endTurnFlowchart.SetIntegerVariable("rarityLevel", 4);
                //     break; 
                // case 2: currentSeq = seq32; break;
                // case 3: currentSeq = seq33; break;
                // case 4:
                //     currentSeq = seq34;
                //     endTurnFlowchart.SetIntegerVariable("rarityLevel", 5);
                //     break;
                // case 5: currentSeq = seq35; break;
                // case 6: 
                //     currentSeq = seq36; 
                //     break;
            // }
            break;
        }


        roundOver = false;
        endTurnFlowchart.SetIntegerVariable("currentTurn", 0);
        endTurnFlowchart.SetIntegerVariable("turnsRemaining", currentSeq.Count);
        endTurnFlowchart.SetIntegerVariable("currentRound", currentRound);
        endTurnFlowchart.SetIntegerVariable("currentAct", currentAct);
        endTurnFlowchart.SetIntegerVariable("totalScore", 0);
        endTurnFlowchart.SetIntegerVariable("playerPos", 0);
        endTurnFlowchart.SetIntegerVariable("witchPos", 0);
        roundText.text = "sheep "+currentRound+" / 5";

        // remove prior timeline points
        GameObject[] oldPoints = GameObject.FindGameObjectsWithTag("timelinePoint");
        foreach (GameObject point in oldPoints) { Destroy(point); }

        // get values for every n% of total distance
        int maxVal = currentSeq[currentSeq.Count-1];
        int increment = (int) Mathf.Floor(maxVal/(positions.Length-1));
        int tempCounter = 0;
        for (int i=0; i < positions.Length; i++)
        {
            positions[i] = tempCounter;
            tempCounter += increment;
        }

        // add new timeline points
        allSpokeObjs = new List<GameObject>();
        allSpokes = new List<Vector3>();
        int numTurns = endTurnFlowchart.GetIntegerVariable("turnsRemaining");
        TextAdapter textAdapter = new TextAdapter();
        for (int i = 0; i < currentSeq.Count; i++)
        {
            GameObject newPoint = Instantiate(prefabSpoke, parentSpoke);
            newPoint.name = "timelinePoint"+(i+1);
            newPoint.tag = "timelinePoint";
            newPoint.transform.localPosition = closestPos(currentSeq[i]);
            newPoint.GetComponent<RectTransform>().sizeDelta = new Vector2(14, 42.5f);

            allSpokeObjs.Add(newPoint);
            allSpokes.Add(newPoint.transform.localPosition);

            GameObject spokeLabel = newPoint.transform.GetChild(0).gameObject;
            // textAdapter.InitFromGameObject(spokeText);
            spokeLabel.transform.GetChild(0).gameObject.GetComponent<TMP_Text>().text = currentSeq[i].ToString();
            spokeLabel.SetActive(false);
        }
        
        endTurnFlowchart.SetIntegerVariable("playerPos", 0);
        endTurnFlowchart.SetIntegerVariable("totalScore", 0);
        endTurnFlowchart.ExecuteBlock("total score to player pos");
        player.transform.localPosition = allSpokes[0] + new Vector3(0, chrHeight, 0);
        witch.transform.localPosition = allSpokes[0] + new Vector3(0, 105, 0);
        endTurnFlowchart.ExecuteBlock("set up sky");
        witch.GetComponent<Image>().sprite = sheep[currentRound-1];

        // activate round spells
        if (spells.spellTrigger == "round")
        { spells.SendMessage(spells.currentSpell); }
    }

    Vector3 closestPos(int checkVal)
    {
        int[] diffs = new int[positions.Length];
        for (int i=0; i < positions.Length; i++) 
        { diffs[i] = (int) Mathf.Abs(checkVal - positions[i]); }

        int index = System.Array.IndexOf(diffs, diffs.Min());
        // Debug.Log(checkVal+" -> "+positions[index]+" at "+index);
        return spokePos[index];
    }

    public void hoverTimeline(bool hovered)
    {
        foreach (GameObject spoke in allSpokeObjs)
        { spoke.transform.GetChild(0).gameObject.SetActive(hovered); }
    }

    void Start()
    {
        pPlayer = player.GetComponent<MMF_Player>();
        wPlayer = witch.GetComponent<MMF_Player>();
        wPos = wPlayer.GetFeedbackOfType<MMF_Position>();

        mostDistance = 0;
        roundOver = false;

        // GameObject[] allPos = GameObject.FindGameObjectsWithTag("timelinePos");
        Vector3 pos = new Vector3(-635f, -1.5f, 0);
        for (int i = 0; i < positions.Length; i++) 
        { 
            spokePos[i] = pos;
            pos = new Vector3(pos.x+25.9f, -1.5f, 0);

            if (i == positions.Length-1) 
            { leavePos = new Vector3(pos.x+400f, 100, 0); }
        }

        //TO ADD: if load save, need to set up diff timeline
        setUpTimeline(1, 1);

        // testing bosses
        // endTurnFlowchart.SetIntegerVariable("currentRound", 3);
        // endTurnFlowchart.SetIntegerVariable("rarityLevel", 2);
        // setUpNextRound();
    }
}
