using System.Collections.Generic;
using UnityEngine;

namespace Dialogue
{
    public class DialogueProviderTemp : DialogueProviderBase
    {
        [SerializeField] private Dictionary<string, BasicDialogueScene> _dialogueScenes;
        
        private BasicDialogueScene _currentDialogueScene;
        private int _currentDialogueIndex;
        
        public override void StartInteraction(string interactionName)
        {
            _currentDialogueScene = _dialogueScenes[interactionName];
            _currentDialogueIndex = 0;
        }

        public override bool HasMoreDialogue()
        {
            return _currentDialogueIndex + 1 < _currentDialogueScene.DialogueLines.Count;
        }

        public override List<DialogueLine> GetDialogueLines()
        {
            var dialogueLine = _currentDialogueScene.DialogueLines[_currentDialogueIndex];
            return dialogueLine.Responses;
        }

        public override PlayerResponseOptions GetPlayerResponseOptions()
        {
            return _currentDialogueScene.PlayerResponses[_currentDialogueIndex];
        }

        public override void SelectPlayerResponse(PlayerResponse response)
        {
            _currentDialogueIndex++;
        }
    }
}