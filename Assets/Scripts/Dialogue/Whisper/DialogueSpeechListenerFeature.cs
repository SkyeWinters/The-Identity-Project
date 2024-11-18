using System;
using Sirenix.OdinInspector;
using UnityEngine;
using Whisper.Utils;

namespace Whisper.Samples
{
    public class DialogueSpeechListenerFeature : MonoBehaviour
    {
        [SerializeField] private WhisperManager _whisper;
        [SerializeField] private MicrophoneRecord _microphoneRecord;
        
        private string _currentResponse;
        private Action _callback;
        
        private void Awake()
        {
            _whisper.OnNewSegment += OnNewSegment;
            _microphoneRecord.OnRecordStop += OnRecordStop;
        }
        
        private void OnDestroy()
        {
            _whisper.OnNewSegment -= OnNewSegment;
            _microphoneRecord.OnRecordStop -= OnRecordStop;
        }
        
        private void OnNewSegment(WhisperSegment segment)
        {
            _currentResponse += segment.Text;
        }
        
        [Button]
        public void StartRecord()
        {
            if (!_microphoneRecord.IsRecording)
            {
                _microphoneRecord.StartRecord();
            }
        }
        
        public void StartRecord(Action onRecordStop)
        {
            if (!_microphoneRecord.IsRecording)
            {
                _microphoneRecord.StartRecord();
                _callback = onRecordStop;
            }
        }
        
        [Button]
        private void StopRecord()
        {
            if (_microphoneRecord.IsRecording)
            {
                _microphoneRecord.StopRecord();
            }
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
    }
}