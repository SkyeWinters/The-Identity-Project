using UnityEngine;

namespace Dialogue
{
    public class DialogueStarter : MonoBehaviour
    {
        [SerializeField] private DialogueManager _dialogueManager;
        [SerializeField] private string _interactionName;
        
        private void Reset()
        {
            _dialogueManager = FindObjectOfType<DialogueManager>();
        }
        
        public void SetInteractionName(string interactionName)
        {
            _interactionName = interactionName;
        }
        
        public void StartSelectedDialogue()
        {
            _dialogueManager.StartInteraction(_interactionName);
        }
        
        public void StartDialogue(string interactionName)
        {
            _dialogueManager.StartInteraction(interactionName);
        }
    }
}