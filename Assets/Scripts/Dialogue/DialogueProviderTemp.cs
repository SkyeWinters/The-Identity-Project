using System.Collections.Generic;
using UnityEngine;

namespace Dialogue
{
    public class DialogueProviderTemp : DialogueProviderBase
    {
        private enum State {Start, Choice, Final, None}
        
        [SerializeField] private List<DialogueLine> _firstDialogue;
        [SerializeField] private Dictionary<PlayerResponse, List<DialogueLine>> _responses;
        
        private BasicDialogueScene _currentDialogueScene;
        private State _state;
        private List<DialogueLine> _response;
        
        public override void StartInteraction(string interactionName)
        {
            _state = State.Start;
        }

        public override bool HasMoreDialogue()
        {
            return _state is not State.None;
        }

        public override List<DialogueLine> GetDialogueLines()
        {
            if (_state == State.Start)
            {
                _state = State.Choice;
                
                return _firstDialogue;
            }
            else
            {
                _state = State.None;
                return _response;
            }
        }

        public override PlayerResponseOptions GetPlayerResponseOptions()
        {
            if (_state == State.Choice)
            {
                var options = new PlayerResponseOptions();
                foreach (var response in _responses.Keys)
                {
                    options.Responses.Add(response);
                }
                
                _state = State.Choice;

                return options;
            }
            else
            {
                return null;
            }
        }

        public override void SelectPlayerResponse(PlayerResponse response)
        {
            if (_state == State.Choice)
            {
                _response = _responses[response];
                _state = State.Final;
            }
        }
    }
}