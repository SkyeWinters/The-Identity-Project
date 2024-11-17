using System;
using UnityEngine;

namespace Dialogue
{
    public abstract class DialogueFeatureBase : MonoBehaviour
    {
        [SerializeField] protected DialogueManager _dialogueManager;

        protected virtual void Reset()
        {
            _dialogueManager = FindObjectOfType<DialogueManager>();
        }

        protected virtual void OnEnable()
        {
            _dialogueManager.OnStartDialogue += OnStartDialogue;
            _dialogueManager.OnStartNPCResponse += OnStartNPCResponse;
            _dialogueManager.OnEndNPCResponse += OnEndNPCResponse;
            _dialogueManager.OnStartPlayerResponse += OnStartPlayerResponse;
            _dialogueManager.OnEndPlayerResponse += OnEndPlayerResponse;
            _dialogueManager.OnShowDialogueLine += OnShowDialogueLine;
            _dialogueManager.OnEndDialogue += OnEndDialogue;
        }
        
        protected virtual void OnDisable()
        {
            _dialogueManager.OnStartDialogue -= OnStartDialogue;
            _dialogueManager.OnStartNPCResponse -= OnStartNPCResponse;
            _dialogueManager.OnEndNPCResponse -= OnEndNPCResponse;
            _dialogueManager.OnStartPlayerResponse -= OnStartPlayerResponse;
            _dialogueManager.OnEndPlayerResponse -= OnEndPlayerResponse;
            _dialogueManager.OnShowDialogueLine -= OnShowDialogueLine;
            _dialogueManager.OnEndDialogue -= OnEndDialogue;
        }
        
        protected virtual void OnStartDialogue(string interactionName) { }
        protected virtual void OnStartNPCResponse() { }
        protected virtual void OnEndNPCResponse() { }
        protected virtual void OnStartPlayerResponse(PlayerResponseOptions playerResponses) { }
        protected virtual void OnEndPlayerResponse(PlayerResponse playerResponse) { }
        protected virtual void OnShowDialogueLine(DialogueLine dialogueLine) { }
        protected virtual void OnEndDialogue() { }
    }
}