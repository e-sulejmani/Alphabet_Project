using UnityEngine;
using System.Collections.Generic;
using System.Linq;

public class SpeakerNPC : MonoBehaviour
{
    public Dialogue dialogue;
    private static List<SpeakerNPC> speakersInRange = new();

    public static SpeakerNPC GetClosest(Vector3 position)
    {
        return speakersInRange
            .Where(speaker => speaker)
            .OrderBy(speaker => (speaker.transform.position - position).sqrMagnitude)
            .FirstOrDefault();
    }

    public void TriggerDialogue()
    {
        if (!dialogue)
        {
            return;
        }

        DialogueBox.Instance.StartDialogue(dialogue);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.TryGetComponent(out Interactor interactor))
        {
            speakersInRange.Add(this);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.TryGetComponent(out Interactor interactor))
        {
            speakersInRange.Remove(this);
        }
    }
}
