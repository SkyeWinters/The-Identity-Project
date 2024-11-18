using System.Linq;
using UnityEngine;
using UnityEngine.Serialization;
using Whisper.Utils;

namespace Whisper.Samples
{
    public class VoiceActivation : MonoBehaviour
    {
        [Tooltip("The sensitivity of the microphone")]
        [SerializeField] private float _silenceBeforeEnd = 2f; 
        [Tooltip("The volume threshold for detecting speech")]
        [SerializeField] private float _speakingThreshold = 0.0005f;
        [Tooltip("The speech feature that is to be notified when speaking starts")]
        [SerializeField] private DialogueSpeechListenerFeature _speechListener;

        private AudioClip _micClip;
        private bool _isSpeaking;
        private string _microphoneName;

        private void Start()
        {
            StartMic();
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
        }

        private void StartRecording()
        {
            _speechListener.StartRecord(StopRecording);
            Debug.Log("Started recording");
            _isSpeaking = true;
        }

        private void StopRecording()
        {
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