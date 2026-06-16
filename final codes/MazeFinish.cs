using UnityEngine;
using UnityEngine.SceneManagement;

public class MazeFinish : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log("Maze Completed!");
            // Load next level or show win panel
        }
    }
}
