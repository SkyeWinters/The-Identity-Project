using System.Collections;
using Sirenix.Utilities;
using UnityEngine;

namespace Dialogue
{
    public class AudioDialogueFeature : DialogueFeatureBase
    {
        [SerializeField] private AudioSource _audioSource;
        [SerializeField] private VoiceLineDatabase _voiceLineDatabase;
        [SerializeField] private bool _continueAfterEnd;
        
        protected override void Reset()
        {
            base.Reset();
            _audioSource = GetComponent<AudioSource>();
        }
        
        protected override void OnShowDialogueLine(DialogueLine dialogueLine)
        {
            if (dialogueLine.Label.IsNullOrWhitespace() || !_voiceLineDatabase.HasVoiceLine(dialogueLine.Label))
            {
                Debug.LogWarning("No voice clip found for dialogue line " + dialogueLine.Label);
                return;
            }
            
            var clip = _voiceLineDatabase.GetVoiceLine(dialogueLine.Label);
            
            _audioSource.Stop();
            _audioSource.clip = clip;
            _audioSource.Play();
            
            if (_continueAfterEnd)
            {
                StopAllCoroutines(); 
                StartCoroutine(ContinueAfterDelay(clip.length));
            }
        }

        protected override void OnEndNPCResponse()
        {
            _audioSource.Stop();
        }

        private IEnumerator ContinueAfterDelay(float delay)
        {
            yield return new WaitForSeconds(delay);
            _dialogueManager.ContinueDialogue();
        }
    }
}