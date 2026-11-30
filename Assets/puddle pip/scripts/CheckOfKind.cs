using UnityEngine;
using System.Collections.Generic;
using System.Linq;
using Fungus;

public class CheckOfKind : MonoBehaviour
{
    public Flowchart flowchart;
    public DoOfKind doKind;
    // List<int> atLeastTwo = new List<int>();

    public void CheckAllDice()
    {
        int d1 = flowchart.GetIntegerVariable("d1Value");
        int d2 = flowchart.GetIntegerVariable("d2Value");
        int d3 = flowchart.GetIntegerVariable("d3Value");
        int d4 = flowchart.GetIntegerVariable("d4Value");
        int d5 = flowchart.GetIntegerVariable("d5Value");
        int d6 = flowchart.GetIntegerVariable("d6Value");
        int d7 = flowchart.GetIntegerVariable("d6Value");

        List<int> allDice = new List<int>() {d1, d2, d3, d4, d5, d6, d7};
        List<int> diceVals = new List<int>();
        List<int> diceNames = new List<int>();
        
        for (int i=1; i <= 7; i++)
        {
            if (flowchart.GetGameObjectVariable("d"+i).activeSelf)
            {
                diceVals.Add(allDice[i-1]);
                diceNames.Add(i);
            }
        }

        var groups = diceVals.GroupBy(i => i);
        // atLeastTwo = new List<int>();

        foreach (var group in groups)
        {
            List<int> diceToAnim = new List<int>();

            switch(group.Count())
            {
                case 7:
                    Debug.Log(group.Key + ": " + group.Count());
                    for (int i = 0; i < diceVals.Count; i++)
                    { 
                        if (diceVals[i] == group.Key) 
                        { diceToAnim.Add(diceNames[i]); }
                    }
                    doKind.sevenKind(diceToAnim[0], diceToAnim[1], diceToAnim[2], diceToAnim[3], diceToAnim[4], diceToAnim[5], diceToAnim[6], true);
                    // atLeastTwo.Add(diceToAnim[0]);
                    // atLeastTwo.Add(diceToAnim[1]);
                    break;

                case 6:
                    Debug.Log(group.Key + ": " + group.Count());
                    for (int i = 0; i < diceVals.Count; i++)
                    { 
                        if (diceVals[i] == group.Key) 
                        { diceToAnim.Add(diceNames[i]); }
                    }
                    doKind.sixKind(diceToAnim[0], diceToAnim[1], diceToAnim[2], diceToAnim[3], diceToAnim[4], diceToAnim[5], true);
                    // atLeastTwo.Add(diceToAnim[0]);
                    // atLeastTwo.Add(diceToAnim[1]);
                    break;

                case 5:
                    Debug.Log(group.Key + ": " + group.Count());
                    for (int i = 0; i < diceVals.Count; i++)
                    { 
                        if (diceVals[i] == group.Key) 
                        { diceToAnim.Add(diceNames[i]); }
                    }
                    doKind.fiveKind(diceToAnim[0], diceToAnim[1], diceToAnim[2], diceToAnim[3], diceToAnim[4], true);
                    // atLeastTwo.Add(diceToAnim[0]);
                    // atLeastTwo.Add(diceToAnim[1]);
                    break;

                case 4:
                    Debug.Log(group.Key + ": " + group.Count());
                    for (int i = 0; i < diceVals.Count; i++)
                    { 
                        if (diceVals[i] == group.Key) 
                        { diceToAnim.Add(diceNames[i]); }
                    }
                    doKind.fourKind(diceToAnim[0], diceToAnim[1], diceToAnim[2], diceToAnim[3], true);
                    // atLeastTwo.Add(diceToAnim[0]);
                    // atLeastTwo.Add(diceToAnim[1]);
                    break;

                case 3:
                    Debug.Log(group.Key + ": " + group.Count());
                    for (int i = 0; i < diceVals.Count; i++)
                    { 
                        if (diceVals[i] == group.Key) 
                        { diceToAnim.Add(diceNames[i]); }
                    }
                    doKind.threeKind(diceToAnim[0], diceToAnim[1], diceToAnim[2], true);
                    // atLeastTwo.Add(diceToAnim[0]);
                    // atLeastTwo.Add(diceToAnim[1]);
                    break;

                case 2:
                    Debug.Log(group.Key + ": " + group.Count());
                    for (int i = 0; i < diceVals.Count; i++)
                    { 
                        if (diceVals[i] == group.Key) 
                        { diceToAnim.Add(diceNames[i]); }
                    }
                    doKind.twoKind(diceToAnim[0], diceToAnim[1]);
                    // atLeastTwo.Add(diceToAnim[0]);
                    // atLeastTwo.Add(diceToAnim[1]);
                    break;
            }
        }
    }

    public void CheckSingleDie(int sDieName)
    {
        int d1 = flowchart.GetIntegerVariable("d1Value");
        int d2 = flowchart.GetIntegerVariable("d2Value");
        int d3 = flowchart.GetIntegerVariable("d3Value");
        int d4 = flowchart.GetIntegerVariable("d4Value");
        int d5 = flowchart.GetIntegerVariable("d5Value");
        int d6 = flowchart.GetIntegerVariable("d6Value");
        int d7 = flowchart.GetIntegerVariable("d7Value");

        List<int> allVals = new List<int>() {d1, d2, d3, d4, d5, d6, d7};
        List<int> diceVals = new List<int>();
        List<int> diceNames = new List<int>();

        int sDieVal = allVals[sDieName-1];

        // if (atLeastTwo.Contains(sDieName))
        // {
        //     atLeastTwo.Remove(sDieName);
        //     foreach (int die in atLeastTwo)
        //     {
        //         if (allVals[die-1] == sDieVal)
        //         { atLeastTwo.Remove(die); break; }
        //     }
        // }

        for (int i=1; i <= 7; i++)
        {
            if (flowchart.GetGameObjectVariable("d"+i).activeSelf && i != sDieName)
            {
                diceVals.Add(allVals[i-1]);
                diceNames.Add(i);
            }
        }
        

        if (diceVals.Contains(sDieVal))
        {
            int ofKind = 0;
            List<int> diceToAnim = new List<int>();

            for (int i = 0; i < diceVals.Count; i++)
            {
                if (diceVals[i] == sDieVal)
                {
                    ofKind++;
                    diceToAnim.Add(diceNames[i]);
                    // Debug.Log(diceNames[i]+" is "+sDieVal);
                }
            }

            switch(ofKind)
            {
                case 6:
                    Debug.Log("seven of a kind "+sDieVal);
                    doKind.sevenKind(sDieName, diceToAnim[0], diceToAnim[1], diceToAnim[2], diceToAnim[3], diceToAnim[4], diceToAnim[5], true);
                    // atLeastTwo.Add(sDieName);
                    // atLeastTwo.Add(diceToAnim[0]);
                    break;

                case 5:
                    Debug.Log("six of a kind "+sDieVal);
                    doKind.sixKind(sDieName, diceToAnim[0], diceToAnim[1], diceToAnim[2], diceToAnim[3], diceToAnim[4], true);
                    // atLeastTwo.Add(sDieName);
                    // atLeastTwo.Add(diceToAnim[0]);
                    break;

                case 4:
                    Debug.Log("five of a kind "+sDieVal);
                    doKind.fiveKind(sDieName, diceToAnim[0], diceToAnim[1], diceToAnim[2], diceToAnim[3], true);
                    // atLeastTwo.Add(sDieName);
                    // atLeastTwo.Add(diceToAnim[0]);
                    break;

                case 3:
                    Debug.Log("four of a kind "+sDieVal);
                    // Debug.Log(sDieName+", "+diceToAnim[0]+", "+diceToAnim[1]+", "+diceToAnim[2]);
                    doKind.fourKind(sDieName, diceToAnim[0], diceToAnim[1], diceToAnim[2], true);
                    // atLeastTwo.Add(sDieName);
                    // atLeastTwo.Add(diceToAnim[0]);
                    break;

                case 2:
                    Debug.Log("three of a kind "+sDieVal);
                    // Debug.Log(sDieName+", "+diceToAnim[0]+", "+diceToAnim[1]);
                    doKind.threeKind(sDieName, diceToAnim[0], diceToAnim[1], true);
                    // atLeastTwo.Add(sDieName);
                    // atLeastTwo.Add(diceToAnim[0]);
                    break;

                case 1:
                    Debug.Log("two of a kind "+sDieVal);
                    // Debug.Log(sDieName+", "+diceToAnim[0]);
                    doKind.twoKind(sDieName, diceToAnim[0]);
                    // atLeastTwo.Add(sDieName);
                    // atLeastTwo.Add(diceToAnim[0]);
                    break;
            }
        }
    }

    public List<int> hasDupes()
    {
        int d1 = flowchart.GetIntegerVariable("d1Value");
        int d2 = flowchart.GetIntegerVariable("d2Value");
        int d3 = flowchart.GetIntegerVariable("d3Value");
        int d4 = flowchart.GetIntegerVariable("d4Value");
        int d5 = flowchart.GetIntegerVariable("d5Value");
        int d6 = flowchart.GetIntegerVariable("d6Value");
        int d7 = flowchart.GetIntegerVariable("d6Value");

        List<int> allDice = new List<int>() {d1, d2, d3, d4, d5, d6, d7};
        List<int> diceVals = new List<int>();
        List<int> diceNames = new List<int>();
        List<int> dupes = new List<int>();
        
        for (int i=1; i <= 7; i++)
        {
            if (flowchart.GetGameObjectVariable("d"+i).activeSelf)
            {
                diceVals.Add(allDice[i-1]);
                diceNames.Add(i);
            }
        }

        var groups = diceVals.GroupBy(i => i);
        foreach (var group in groups)
        {
            if (group.Count() > 1)
            {
                for (int i = 0; i < diceVals.Count; i++)
                { 
                    if (diceVals[i] == group.Key) 
                    { dupes.Add(diceNames[i]); }
                }
            }
        }

        return dupes;
    }
}
