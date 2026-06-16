using UnityEngine;

public class KeyDeactivate : MonoBehaviour
{
    public QuestionManager questionManager;

    public int questionIndex;   // set manually in Inspector
    private bool asked = false;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player") && !asked)
        {
            asked = true;
            questionManager.AskQuestion(gameObject, questionIndex);
        }
    }

    public void ResetAsked()
    {
        asked = false;
    }
}