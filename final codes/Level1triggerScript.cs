using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Level1triggerScript : MonoBehaviour
{
    public GameObject levelCanva;
    void Start()
    {
        levelCanva.SetActive(false);
    }

    // Update is called once per frame
    private void OnTriggerEnter2D(Collider2D collision)
    {
        levelCanva.SetActive(true);
    }
}
