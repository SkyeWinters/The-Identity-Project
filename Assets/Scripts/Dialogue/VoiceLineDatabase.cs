using System.Collections.Generic;
using System.IO;
using System.Linq;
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
            _voiceLines.Clear();
            Debug.Log($"Gathering voicelines from {fullFilePath}");
            
            // Verify that the directory exists
            if (!Directory.Exists(fullFilePath))
            {
                Directory.CreateDirectory(fullFilePath);
                Debug.Log($"Created directory {fullFilePath}");
            }
            
            var files = GatherFilesInDirectory(fullFilePath, filePath);
            foreach (var (key, value) in files)
            {
                _voiceLines.Add(key, value);
            }
            
            #else
            Debug.LogError("This method is only available in the Unity Editor");
            #endif
        }

        private List<(string, AudioClip)> GatherFilesInDirectory(string directory, string filePath)
        {
            #if UNITY_EDITOR
            var files = Directory.GetFiles(directory, "*.mp3");
            var output = new List<(string, AudioClip)>();
            
            // Get all files from subdirectories
            var subDirectories = Directory.GetDirectories(directory);
            foreach (var subDirectory in subDirectories)
            {
                output.AddRange(GatherFilesInDirectory(subDirectory, filePath + "/" + Path.GetFileName(subDirectory)));
            }
            
            // Add all files in the current directory
            foreach (var file in files)
            {
                var fileName = Path.GetFileNameWithoutExtension(file);
                var audioClipPath = Path.Combine("Assets", filePath, fileName + ".mp3");
                Debug.Log($"Adding {audioClipPath}");
                var audioClip = UnityEditor.AssetDatabase.LoadAssetAtPath<AudioClip>(audioClipPath);
                output.Add((fileName, audioClip));
            }
            
            return output;
            #else
            return new List<(string, AudioClip)>();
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