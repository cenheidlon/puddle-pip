using UnityEngine;
using Fungus;

public class CallSpecificBlock : MonoBehaviour
{
    public Flowchart flowchart;

    public void CallFirstName()
    {
        flowchart.ExecuteBlock("update/first name");
    }

    public void CallLastName()
    {
        flowchart.ExecuteBlock("update/last name");
    }

    public void CallSlot1()
    {
        flowchart.ExecuteBlock("name/slot 1");
    }

    public void CallSlot2()
    {
        flowchart.ExecuteBlock("name/slot 2");
    }

    public void CallSlot3()
    {
        flowchart.ExecuteBlock("name/slot 3");
    }

    public void CallSlot4()
    {
        flowchart.ExecuteBlock("name/slot 4");
    }

    public void CallSlot5()
    {
        flowchart.ExecuteBlock("name/slot 5");
    }
}
