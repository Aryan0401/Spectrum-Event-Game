using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class MazeTimerLink : MonoBehaviour
{
    public TMP_Text timerText;

    void Start()
    {
        if (GameTimer.instance != null)
        {
            GameTimer.instance.SetTimerText(timerText);
        }
    }
}
