using UnityEngine;

public class DialogueAnimationEvents : MonoBehaviour
{
    public DialogueManager dialogueManager;

    public void OnDoneOpenAnimationFinished()
    {
        dialogueManager.OnDoneOpenAnimationFinished();
    }

    public void OnDoneCloseAnimationFinished()
    {
        dialogueManager.OnDoneCloseAnimationFinished();
    }
}