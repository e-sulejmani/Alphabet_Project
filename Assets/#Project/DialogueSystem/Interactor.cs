using UnityEngine;

public class Interactor : MonoBehaviour
{

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.F))
        {
            Interact();
        }
    }

    //private void OnInteract()
    //{
    //    Interact();
    //}

    private void Interact()
    {
        if (DialogueBox.Instance.IsOpen)
        {
            DialogueBox.Instance.Next();
        }
        else
        {
            var closest = SpeakerNPC.GetClosest(transform.position);

            if (closest)
            {
                closest.TriggerDialogue();
            }
        }
    }
}
