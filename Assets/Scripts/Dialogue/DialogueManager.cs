using System;
using System.Collections;
using System.Collections.Generic;
using Arcweave;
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

        [SerializeField] private ArcweavePlayer arcweavePlayer;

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
            
            arcweavePlayer.StartInteraction(interactionName);
            OnStartDialogue?.Invoke(interactionName);
            StartCoroutine(StartNPCResponse(arcweavePlayer.GetDialogueLines()));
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
        
        public void SelectOption(string choice)
        {
            if (_optionSelectedIndex != -1) return;
            
            _optionSelectedIndex = arcweavePlayer.GetPlayerResponseOptions().Responses
                .FindIndex(x => x.Text.Equals(choice, StringComparison.CurrentCultureIgnoreCase));

            if (_optionSelectedIndex == -1) return;
            SelectOption(_optionSelectedIndex);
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
            
            if (arcweavePlayer.HasMoreDialogue()) 
                StartCoroutine(StartPlayerResponse(arcweavePlayer.GetPlayerResponseOptions()));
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
            arcweavePlayer.SelectPlayerResponse(_optionSelectedIndex);
            OnEndPlayerResponse?.Invoke(playerResponses.Responses[_optionSelectedIndex]);
            
            StartCoroutine(StartNPCResponse(arcweavePlayer.GetDialogueLines()));
        }
        
        private void EndDialogue()
        {
            OnEndDialogue?.Invoke();
            _isDialogueActive = false;
        }
    }
}