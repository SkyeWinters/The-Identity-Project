using TMPro;
using UnityEngine;

namespace Dialogue
{
    public class DialogueBoxFeature : DialogueFeatureBase
    {
        [SerializeField] private GameObject _dialogueBox;
        [SerializeField] private TMP_Text _dialogueText;

        private void Start()
        {
            _dialogueBox.SetActive(false);
        }

        protected override void OnStartNPCResponse()
        {
            _dialogueBox.SetActive(true);
        }
        
        protected override void OnShowDialogueLine(DialogueLine dialogueLine)
        {
            _dialogueText.text = dialogueLine.Text.Replace("<p>", "").Replace("</p>", "").Split(":")[1].Trim();
        }
        
        protected override void OnEndNPCResponse()
        {
            _dialogueBox.SetActive(false);
        }
    }
}