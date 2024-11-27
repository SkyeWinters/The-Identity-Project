using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Serialization;

namespace Dialogue
{
    public class DialogueEventFeature : DialogueFeatureBase
    {
        private enum Type { Choice, Interaction }
        
        [SerializeField] private UnityEvent<string> _onEvent;
        [FormerlySerializedAs("_choiceNeeded")] [SerializeField] private string _match;
        [SerializeField] private Type _type;

        protected override void OnStartDialogue(string interactionName)
        {
            if (_type is not Type.Interaction) return;
            
            if (interactionName.Equals(_match, StringComparison.CurrentCultureIgnoreCase))
            {
                Debug.Log("Event triggered for interaction: " + _match);
                _onEvent.Invoke(_match);
            }
        }

        protected override void OnEndPlayerResponse(PlayerResponse playerResponse)
        {
            if (_type is not Type.Choice) return;
            
            if (playerResponse.Text.Equals(_match, StringComparison.CurrentCultureIgnoreCase))
            {
                Debug.Log("Event triggered for choice: " + _match);
                _onEvent.Invoke(_match);
            }
        }
    }
}