using UnityEngine;
using UnityEngine.UI;

public class ScrollBarControl : MonoBehaviour
{
    public Scrollbar scrollView;

    public void BarToBottom()
    {
        scrollView.value = 0;
    }

    public void BarToTop()
    {
        scrollView.value = 1;
    }
}
