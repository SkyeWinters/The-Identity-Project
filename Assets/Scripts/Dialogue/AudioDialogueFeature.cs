using System;
using UnityEngine;

namespace Dialogue
{
    public class AudioDialogueFeature : DialogueFeatureBase
    {
        [SerializeField] private AudioSource _audioSource;
        
        protected override void Reset()
        {
            base.Reset();
            _audioSource = GetComponent<AudioSource>();
        }
        
        protected override void OnShowDialogueLine(DialogueLine dialogueLine)
        {
            if (dialogueLine.Voice == null)
            {
                Debug.LogWarning("No voice clip found for dialogue line " + dialogueLine);
                return;
            }
            _audioSource.PlayOneShot(dialogueLine.Voice);
        }
    }
}