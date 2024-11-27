using UnityEngine;

namespace Dialogue
{
    public class DialogueChoiceSelector : MonoBehaviour
    {
        [SerializeField] private DialogueManager _dialogueManager;

        private void Reset()
        {
            _dialogueManager = FindObjectOfType<DialogueManager>();
        }
        
        public void SelectChoice(int index)
        {
            _dialogueManager.SelectOption(index);
        }

        public void SelectChoice(string choice)
        {
            Debug.Log("Selecting: " + choice);
            _dialogueManager.SelectOption(choice);
        }
    }
}