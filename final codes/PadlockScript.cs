using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PadlockScript : MonoBehaviour
{
    public GameObject keypadCanvas;
    public Door door;
    void Start()
    {
        keypadCanvas.SetActive(false);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            keypadCanvas.SetActive(true);
            keypadCanvas.GetComponent<KeypadController>().SetDoor(door);
        }

    }
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            keypadCanvas.SetActive(false);
        }

       
    }
}
