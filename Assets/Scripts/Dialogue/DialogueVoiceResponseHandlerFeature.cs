using Oculus.Voice.Dictation;
using UnityEngine;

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
            
            var responseIndex = _playerResponses.Responses.FindIndex(r => GetPlainText(response).Contains(GetPlainText(r.Text)));
            if (responseIndex == -1)
            {
                Debug.LogWarning("Voice response not found: " + response + " - please try again");
                _voiceRecorder.Deactivate();
                _voiceRecorder.Activate();
                return;
            }
            
            Debug.Log("Voice response found: " + response);
            _dialogueManager.SelectOption(responseIndex);
        }

        private string GetPlainText(string original)
        {
            return original.Replace(".", "").Replace(",", "").ToLower();
        }
    }
}