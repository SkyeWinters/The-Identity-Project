using System;
using System.Collections;
using UnityEngine;

namespace Dialogue
{
    public class AudioDialogueFeature : DialogueFeatureBase
    {
        [SerializeField] private AudioSource _audioSource;
        [SerializeField] private bool _continueAfterEnd;
        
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
            if (_continueAfterEnd) StartCoroutine(ContinueAfterDelay(dialogueLine.Voice.length));
        }
        
        private IEnumerator ContinueAfterDelay(float delay)
        {
            yield return new WaitForSeconds(delay);
            _dialogueManager.ContinueDialogue();
        }
    }
}