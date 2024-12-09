using Dialogue.Whisper;
using Oculus.Voice.Dictation;
using UnityEngine;
using Whisper;

namespace Dialogue
{
    public class DialogueVoiceResponseHandlerFeature : DialogueFeatureBase
    {
        [SerializeField] private AppDictationExperience _voiceRecorder;
        
        private PlayerResponseOptions _playerResponses;
        private bool _playerResponding;
        
        protected override void OnStartPlayerResponse(PlayerResponseOptions playerResponses)
        {
            _playerResponses = playerResponses;
            _playerResponding = true;
            _voiceRecorder.Activate();
        }
        
        protected override void OnEndPlayerResponse(PlayerResponse playerResponse)
        {
            _playerResponding = false;
            _voiceRecorder.Deactivate();
        }

        public void ProcessVoiceResponse(string response)
        {
            if (!_playerResponding) return;
            
            var responseIndex = _playerResponses.Responses.FindIndex(r => response.ToLower().Contains(r.Text.ToLower()));
            if (responseIndex == -1)
            {
                _voiceRecorder.Activate();
                return;
            }
            
            _dialogueManager.SelectOption(responseIndex);
        }
    }
}