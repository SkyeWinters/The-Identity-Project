using System;
using UnityEngine;

namespace Dialogue
{
    public enum Emotion
    {
        Neutral,
        Happy,
        Angry,
        Disgust,
        Fear
    }
    
    [Serializable]
    public class DialogueLine
    {
        public string Text;
        public string Speaker;
        public Emotion EmotionType;
        public AudioClip Voice;

        public override string ToString()
        {
            return $"{Speaker} ({EmotionType}): {Text}";
        }
    }
}