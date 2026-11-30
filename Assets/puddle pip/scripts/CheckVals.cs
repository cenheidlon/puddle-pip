using UnityEngine;
using System.Collections.Generic;
using Fungus;

public class CheckVals : MonoBehaviour
{
    public Flowchart flowchart;
    public DoVals doVals;

    public void CheckAllDice()
    {
        for (int i = 1; i <= flowchart.GetIntegerVariable("activeDice"); i++)
        {
            CheckSingleDie(i);
        }

        CheckAllHighLow();
    }

    public void CheckSingleDie(int dieName)
    {
        int dieVal = flowchart.GetIntegerVariable("d"+dieName+"Value");
        doVals.rolledVal(dieName, dieVal);

        // if (dieVal < 4)
        // {
        //     // call low
        // }
        // else 
        // {
        //     // call high
        // }

        if (dieVal%2 == 0)
        {
            doVals.rolledEven(dieName);
        }
        else 
        {
            doVals.rolledOdd(dieName);
        }
    }

    public void CheckAllHighLow()
    {
        int d1 = flowchart.GetIntegerVariable("d1Value");
        int d2 = flowchart.GetIntegerVariable("d2Value");
        int d3 = flowchart.GetIntegerVariable("d3Value");
        int d4 = flowchart.GetIntegerVariable("d4Value");
        int d5 = flowchart.GetIntegerVariable("d5Value");
        int d6 = flowchart.GetIntegerVariable("d6Value");
        int d7 = flowchart.GetIntegerVariable("d7Value");

        List<int> allDice = new List<int>() {d1, d2, d3, d4, d5, d6, d7};
        List<int> lowDice = new List<int>();
        List<int> highDice = new List<int>();

        for (int i=1; i <= 7; i++)
        {
            if (flowchart.GetGameObjectVariable("d"+i).activeSelf)
            {
                int die = allDice[i-1];
                
                if (die < 4)
                {
                    lowDice.Add(die);
                }
                else
                {
                    highDice.Add(die);
                }
            }
        }

        int numDice = flowchart.GetIntegerVariable("activeDice");
        if (lowDice.Count == numDice)
        {
            Debug.Log("all low");
            doVals.rolledAllLow();
        }
        else if (highDice.Count == numDice)
        {
            Debug.Log("all high");
            doVals.rolledAllHigh();
        }
    }
}
