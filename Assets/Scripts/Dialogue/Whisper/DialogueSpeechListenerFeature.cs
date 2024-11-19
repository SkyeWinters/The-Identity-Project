using System;
using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.Serialization;
using Whisper;
using Whisper.Utils;

namespace Dialogue.Whisper
{
    public class DialogueSpeechListenerFeature : MonoBehaviour
    {
        [SerializeField] private WhisperManager _whisper;
        [SerializeField] private AutoVoiceRecorder _autoAudioRecorder;
        [SerializeField] private MicrophoneRecord _manualAudioRecorder;
        [SerializeField, ReadOnly] private bool _automaticMode;
        
        private string _currentResponse;
        private Action _callback;
        
        private void OnEnable()
        {
            _automaticMode = false;
            _manualAudioRecorder.enabled = true;
            _autoAudioRecorder.enabled = false;
        }
        
        private void Start()
        {
            _whisper.OnNewSegment += OnNewSegment;
            _autoAudioRecorder.OnRecordStop += OnRecordStop;
            _manualAudioRecorder.OnRecordStop += OnRecordStop;
        }

        private void OnDestroy()
        {
            _whisper.OnNewSegment -= OnNewSegment;
            _autoAudioRecorder.OnRecordStop -= OnRecordStop;
            _manualAudioRecorder.OnRecordStop -= OnRecordStop;
        }
        
        private void OnNewSegment(WhisperSegment segment)
        {
            _currentResponse += segment.Text;
        }
        
        [Button]
        public void StartRecord()
        {
            if (_automaticMode) return;
            
            if (!_manualAudioRecorder.IsRecording)
            {
                _manualAudioRecorder.StartRecord();
            }
        }
        
        [Button]
        private void StopRecord()
        {
            if (_manualAudioRecorder.IsRecording)
            {
                _manualAudioRecorder.StopRecord();
            }
        }
        
        [Button]
        private void SwapMode()
        {
            _automaticMode = !_automaticMode;
            _manualAudioRecorder.enabled = !_automaticMode;
            _autoAudioRecorder.enabled = _automaticMode;
        }
        
        private async void OnRecordStop(AudioChunk audioRecorded)
        {
            _currentResponse = string.Empty;
            var response =
                await _whisper.GetTextAsync(audioRecorded.Data, audioRecorded.Frequency, audioRecorded.Channels);
            if (response == null)
            {
                Debug.Log("No response from Whisper");
                return;
            }

            _currentResponse = response.Result;
            Debug.Log($"Response: {_currentResponse}");
            _callback?.Invoke();
        }
        
        private async void OnRecordStop(AudioClip audioRecorded)
        {
            _currentResponse = string.Empty;
            var data = new float[audioRecorded.samples];
            audioRecorded.GetData(data, 0);
            var response =
                await _whisper.GetTextAsync(data, audioRecorded.frequency, audioRecorded.channels);
            if (response == null)
            {
                Debug.Log("No response from Whisper");
                return;
            }

            _currentResponse = response.Result;
            Debug.Log($"Response: {_currentResponse}");
            _callback?.Invoke();
        }
    }
}