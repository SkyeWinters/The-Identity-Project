using System;
using System.Linq;
using UnityEngine;

namespace Dialogue.Whisper
{
    public class AutoVoiceRecorder : MonoBehaviour
    {
        [Tooltip("The sensitivity of the microphone")]
        [SerializeField] private float _silenceBeforeEnd = 2f; 
        [Tooltip("The volume threshold for detecting speech")]
        [SerializeField] private float _speakingThreshold = 0.0005f;

        [Header("Debug")] 
        [SerializeField] private bool _repeat;
        [SerializeField] private AudioSource _audioSource;
        
        private AudioClip _micClip;
        private bool _isSpeaking;
        private string _microphoneName;
        private float _startTime;
        private bool _isOn;
        
        public Action<AudioClip> OnRecordStop;

        private void OnEnable()
        {
            _isSpeaking = false;

            StartMic();
        }

        public void TurnOn()
        {
            _isOn = true;
        }

        public void TurnOff()
        {
            _isOn = false;
        }
        
        private void StartMic()
        {
            if (Microphone.devices.Length > 0)
            {
                _microphoneName = Microphone.devices[0];
                _micClip = Microphone.Start(_microphoneName, true, 10, 44100);
                Debug.Log("Microphone started");
            }
            else
            {
                Debug.LogError("No microphone detected!");
            }
        }

        private void Update()
        {
            if (_micClip == null) return;
            
            var volume = GetMicVolume();
            if (volume > _speakingThreshold && !_isSpeaking)
            {
                StartRecording();
            }
            else if (volume < _speakingThreshold && _isSpeaking && Time.time - _startTime > _silenceBeforeEnd)
            {
                StopRecording();
            }
        }

        private void StartRecording()
        {
            _startTime = Time.time;
            _isSpeaking = true;
            Debug.Log("Started recording");
        }

        private void StopRecording()
        {
            if (!_isOn) return;
            
            var frequency = _micClip.frequency;
            var timeLength = Time.time - (_startTime - 1);
            var micPosition = Microphone.GetPosition(_microphoneName);
            var endPosition = _micClip.samples;
            var sampleLength = Mathf.RoundToInt(frequency * timeLength);
            var samples = new float[micPosition];
            var newClip = AudioClip.Create("RecordedClip", samples.Length, 1, frequency, false);
            
            if (sampleLength > micPosition)
            {
                _micClip.GetData(samples, 0);
                var loopedBeginning = new float[sampleLength - micPosition];
                _micClip.GetData(loopedBeginning, endPosition - loopedBeginning.Length);
                newClip.SetData(loopedBeginning, 0);
                newClip.SetData(samples, loopedBeginning.Length);
            }
            else
            {
                _micClip.GetData(samples, micPosition - sampleLength);
                newClip.SetData(samples, 0);
            }
            
            if (_repeat)
            {
                _audioSource.clip = newClip;
                _audioSource.Play();
            }
            
            OnRecordStop?.Invoke(newClip);
            
            _isSpeaking = false;
            Debug.Log("Stopped recording");
            StartMic();
        }

        private float GetMicVolume()
        {
            if (_micClip == null) return 0;
            if (Microphone.GetPosition(_microphoneName) < 1) return 0;

            var sampleLength = Mathf.Min(128, Microphone.GetPosition(_microphoneName));
            var samples = new float[sampleLength];
            _micClip.GetData(samples, Microphone.GetPosition(_microphoneName) - samples.Length);
            
            var sumOfSquares = samples.Sum(sample => sample * sample);
            return Mathf.Sqrt(sumOfSquares / samples.Length);
        }
    }
}