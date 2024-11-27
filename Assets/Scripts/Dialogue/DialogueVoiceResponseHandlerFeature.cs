using Dialogue.Whisper;
using UnityEngine;
using Whisper;

namespace Dialogue
{
    public class DialogueVoiceResponseHandlerFeature : DialogueFeatureBase
    {
        [SerializeField] private WhisperManager _whisper;
        [SerializeField] private AutoVoiceRecorder _voiceRecorder;
        
        private PlayerResponseOptions _playerResponses;
        private bool _playerResponding;
        
        private void Start()
        {
            _voiceRecorder.OnRecordStop += OnRecordStop;
            _voiceRecorder.TurnOff();
        }
        
        private void OnDestroy()
        {
            _voiceRecorder.OnRecordStop -= OnRecordStop;
        }
        
        protected override void OnStartPlayerResponse(PlayerResponseOptions playerResponses)
        {
            _playerResponses = playerResponses;
            _playerResponding = true;
            _voiceRecorder.TurnOn();
        }
        
        protected override void OnEndPlayerResponse(PlayerResponse playerResponse)
        {
            _playerResponding = false;
            _voiceRecorder.TurnOff();
        }

        public void ProcessVoiceResponse(string response)
        {
            if (!_playerResponding) return;
            
            var responseIndex = _playerResponses.Responses.FindIndex(r => response.ToLower().Contains(r.Text.ToLower()));
            if (responseIndex == -1) return;
            
            _dialogueManager.SelectOption(responseIndex);
        }
        
        private async void OnRecordStop(AudioClip audioRecorded)
        {
            var data = new float[audioRecorded.samples];
            audioRecorded.GetData(data, 0);
            var timer = Time.realtimeSinceStartup;
            var response = await _whisper.GetTextAsync(data, audioRecorded.frequency, audioRecorded.channels);
            Debug.Log($"Response time: {Time.realtimeSinceStartup - timer}");
            if (response == null)
            {
                Debug.Log("No response from Whisper");
                return;
            }

            var currentResponse = response.Result;
            Debug.Log($"Response: {currentResponse }");
            ProcessVoiceResponse(currentResponse );
        }
    }
}