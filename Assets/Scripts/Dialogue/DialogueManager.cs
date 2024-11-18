using System;
using System.Collections;
using System.Collections.Generic;
using Sirenix.OdinInspector;
using UnityEngine;

namespace Dialogue
{
    public class DialogueManager : MonoBehaviour
    {
        public event Action<string> OnStartDialogue;
        public event Action OnStartNPCResponse;
        public event Action OnEndNPCResponse;
        public event Action<PlayerResponseOptions> OnStartPlayerResponse;
        public event Action<PlayerResponse> OnEndPlayerResponse;
        public event Action<DialogueLine> OnShowDialogueLine;
        public event Action OnEndDialogue;

        [SerializeField] private DialogueProviderBase _dialogueProviderBase;

        private bool _isDialogueActive;
        private bool _waitingForContinue;
        private int _optionSelectedIndex;
        
        [Button]
        public void StartInteraction(string interactionName)
        {
            if (_isDialogueActive)
            {
                Debug.LogWarning("Dialogue already active");
                return;
            }
            _isDialogueActive = true;
            
            _dialogueProviderBase.StartInteraction(interactionName);
            OnStartDialogue?.Invoke(interactionName);
            StartCoroutine(StartNPCResponse(_dialogueProviderBase.GetDialogueLines()));
        }

        [Button]
        public void ContinueDialogue()
        {
            _waitingForContinue = false;
        }

        [Button]
        public void SelectOption(int index)
        {
            _optionSelectedIndex = index;
        }

        private IEnumerator StartNPCResponse(List<DialogueLine> dialogueLines)
        {
            OnStartNPCResponse?.Invoke();
            foreach (var dialogueLine in dialogueLines)
            {
                DisplayNPCResponse(dialogueLine);
                _waitingForContinue = true;
                yield return new WaitWhile(() => _waitingForContinue);
            }
            OnEndNPCResponse?.Invoke();
            
            if (_dialogueProviderBase.HasMoreDialogue()) 
                StartCoroutine(StartPlayerResponse(_dialogueProviderBase.GetPlayerResponseOptions()));
            else
                EndDialogue();
        }

        private void DisplayNPCResponse(DialogueLine dialogueLine)
        {
            OnShowDialogueLine?.Invoke(dialogueLine);
        }
        
        private IEnumerator StartPlayerResponse(PlayerResponseOptions playerResponses)
        {
            OnStartPlayerResponse?.Invoke(playerResponses);
            _optionSelectedIndex = -1;
            yield return new WaitWhile(() => _optionSelectedIndex == -1);
            _dialogueProviderBase.SelectPlayerResponse(playerResponses.Responses[_optionSelectedIndex]);
            OnEndPlayerResponse?.Invoke(playerResponses.Responses[_optionSelectedIndex]);
            
            StartCoroutine(StartNPCResponse(_dialogueProviderBase.GetDialogueLines()));
        }
        
        private void EndDialogue()
        {
            OnEndDialogue?.Invoke();
            _isDialogueActive = false;
        }
    }
}