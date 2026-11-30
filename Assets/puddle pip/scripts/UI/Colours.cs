using UnityEngine;

public class Colours : MonoBehaviour
{
    public string orange;
    public string lime;
    public string purple;
    public string pink;

    public string ddBlue;
    public string dBlue;
    public string blue;
    public string softBlue;
    public string sourBlue;

    public string blueGreen;
    public string ddGreen;
    public string dGreen;
    public string green;

    public string sourRed;
    public string red;

    public string dYellow;
    public string yellow;
    public string greenYellow;
    public string gold;

    public string black;
    public string white;

    public string bba;
    public string bmu;
    public string nba;
    public string nmu;
    public string money;
    public string rr;
    public string mute;
    public string add;
    public string spend;
    public string score;
    public string misc;

    void Start() { setColours(); }

    public void setColours()
    {
        // old colours //
        orange = "#f09419";
        // yellow = "#fccd51";
        lime = "#e3f333";
        // green = "#4dc999";
        purple = "#be9ade";
        pink = "#f15aa1";
        // end sec //

        dBlue = "#0051cf"; 
        sourRed = "#f15b30";
        red = "#dc5f3a";
        dGreen = "#58bb7b";
        dYellow = "#ffd336";

        black = "#000000";
        white = "#ffffff";

        // may change //
        ddBlue = "#1b4997";
        blue = "#1a8efd";
        softBlue = "#a2e1f9";
        sourBlue = "#04fffb";

        ddGreen = "#3e8356";
        blueGreen = "#08adbd";
        green = "#b6ff06";

        yellow = "#ffff57";
        greenYellow = "#dcf95f";
        gold = "#d38b27";
        // end sec // 

        bba = dGreen;
        bmu = orange;
        nba = ddGreen;
        nmu = pink;
        money = gold;
        rr = blue;
        mute = blueGreen;
        add = softBlue;
        spend = sourRed;
        score = yellow;
        misc = sourBlue;
    }
}
