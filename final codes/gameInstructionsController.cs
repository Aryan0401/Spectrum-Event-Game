using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class gameInstructionsController : MonoBehaviour
{
    // Start is called before the first frame update
    public GameObject rulesCanvas;
    void Start()
    {
        rulesCanvas.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void showRules()
    {
        rulesCanvas.SetActive(!rulesCanvas.activeSelf);
    }
}
