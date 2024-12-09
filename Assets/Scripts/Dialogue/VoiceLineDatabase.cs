using System.Collections.Generic;
using System.IO;
using Sirenix.OdinInspector;
using UnityEngine;

namespace Dialogue
{
    [CreateAssetMenu(menuName = "Custom/VoiceLines", fileName = "VoiceLineDatabase", order = 0)]
    public class VoiceLineDatabase : SerializedScriptableObject
    {
        [SerializeField] private Dictionary<string, AudioClip> _voiceLines = new();

        [Button]
        public void CreateDatabase(string filePath)
        {
            #if UNITY_EDITOR
            var fullFilePath = Path.Combine(Application.dataPath, filePath);
            Debug.Log($"Gathering voicelines from {fullFilePath}");
            
            // Verify that the directory exists
            if (!Directory.Exists(fullFilePath))
            {
                Directory.CreateDirectory(fullFilePath);
                Debug.Log($"Created directory {fullFilePath}");
            }
            
            
            // Load all audio clips from the directory
            var files = Directory.GetFiles(fullFilePath, "*.mp3");
            
            _voiceLines.Clear();
            foreach (var file in files)
            {
                var fileName = Path.GetFileNameWithoutExtension(file);
                var audioClipPath = Path.Combine("Assets", filePath, fileName + ".mp3");
                var audioClip = UnityEditor.AssetDatabase.LoadAssetAtPath<AudioClip>(audioClipPath);
                _voiceLines.Add(fileName, audioClip);
            }
            #else
            Debug.LogError("This method is only available in the Unity Editor");
            #endif
        }
        
        public AudioClip GetVoiceLine(string key)
        {
            return _voiceLines[key];
        }
        
        public bool HasVoiceLine(string key)
        {
            return _voiceLines.ContainsKey(key);
        }
    }
}