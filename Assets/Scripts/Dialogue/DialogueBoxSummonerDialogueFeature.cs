using UnityEngine;

namespace Dialogue
{
    public class DialogueBoxSummonerDialogueFeature : DialogueFeatureBase
    {
        [SerializeField] private GameObject _dialogueBox;
        [SerializeField] private string _npcName;

        protected override void OnStartDialogue(string interactionName)
        {
            base.OnStartDialogue(interactionName);
            if (interactionName == _npcName)
            {
                _dialogueBox.transform.position = transform.position;
            }
        }
    }
}