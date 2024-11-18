using System.Collections.Generic;
using UnityEngine;

namespace Dialogue.Whisper
{
    [RequireComponent(typeof(AudioSource))]
    public class VoiceRecorder : MonoBehaviour
    {
        public float silenceThreshold = 0.02f; // Adjust based on microphone sensitivity
        public int sampleRate = 44100;
        public float silenceDuration = 2.0f; // Time to wait before considering the user has stopped speaking
        public float startBufferDuration = 0.5f; // Buffer at the start to prevent clipping

        private AudioSource audioSource;
        private string microphone;
        private bool isRecording = false;
        private float silenceTimer = 0f;

        private List<float> recordedSamples = new List<float>();
        private int startBufferSamples;

        void Start()
        {
            audioSource = GetComponent<AudioSource>();

            // Get the default microphone
            if (Microphone.devices.Length > 0)
            {
                microphone = Microphone.devices[0];
            }
            else
            {
                Debug.LogError("No microphone detected.");
            }

            startBufferSamples = Mathf.RoundToInt(startBufferDuration * sampleRate);
        }

        void Update()
        {
            if (microphone == null) return;

            // Check if microphone is already recording
            if (!Microphone.IsRecording(microphone))
            {
                Microphone.Start(microphone, true, 1, sampleRate);
            }

            // Get microphone data
            float[] micData = new float[128];
            int micPosition = Microphone.GetPosition(microphone) - micData.Length + 1;
            if (micPosition < 0) return;

            Microphone.GetPosition(microphone); // Needed to update the microphone position

            // Calculate the average volume
            float micLevel = GetAverageVolume(micData);

            if (micLevel > silenceThreshold)
            {
                if (!isRecording)
                {
                    isRecording = true;
                    silenceTimer = 0f;
                    recordedSamples.Clear();
                    // Add initial buffer silence
                    for (int i = 0; i < startBufferSamples; i++)
                    {
                        recordedSamples.Add(0f);
                    }
                }

                // Capture microphone audio
                float[] samples = new float[128];
                Microphone.GetPosition(microphone);
                audioSource.clip.GetData(samples, micPosition);
                recordedSamples.AddRange(samples);
            }
            else
            {
                if (isRecording)
                {
                    silenceTimer += Time.deltaTime;
                    if (silenceTimer >= silenceDuration)
                    {
                        isRecording = false;
                        PlayRecordedAudio();
                    }
                }
            }
        }

        void PlayRecordedAudio()
        {
            // Create a new audio clip
            AudioClip clip = AudioClip.Create("RecordedClip", recordedSamples.Count, 1, sampleRate, false);
            clip.SetData(recordedSamples.ToArray(), 0);
            audioSource.clip = clip;
            audioSource.Play();

            // Stop the microphone
            Microphone.End(microphone);
        }

        float GetAverageVolume(float[] data)
        {
            float sum = 0f;
            foreach (var d in data)
            {
                sum += Mathf.Abs(d);
            }
            return sum / data.Length;
        }
    }
}
