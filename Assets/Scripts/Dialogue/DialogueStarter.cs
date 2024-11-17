using UnityEngine;

namespace Dialogue
{
    public class DialogueStarter : MonoBehaviour
    {
        [SerializeField] private DialogueManager _dialogueManager;

        private void Reset()
        {
            _dialogueManager = FindObjectOfType<DialogueManager>();
        }
        
        public void StartDialogue(string interactionName)
        {
            _dialogueManager.StartInteraction(interactionName);
        }
    }
}