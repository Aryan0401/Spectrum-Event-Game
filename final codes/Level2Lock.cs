using UnityEngine;
using TMPro;

public class Level2Lock : MonoBehaviour
{
    public GameObject Door;
    public GameObject[] Key;
    public TMP_Text progressText;

    private int collectedKeys = 0;

    void Start()
    {
        UpdateUI();
    }

    public void KeyCollected()
    {
        collectedKeys++;
        UpdateUI();

        if (collectedKeys >= Key.Length)
        {
            Door.SetActive(false);
        }
    }

    void UpdateUI()
    {
        progressText.text = "Buttons Pressed: " + collectedKeys + " / " + Key.Length;
    }
}