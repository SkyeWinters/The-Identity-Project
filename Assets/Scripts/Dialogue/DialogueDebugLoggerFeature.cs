using UnityEngine;

namespace Dialogue
{
    public class DialogueDebugLoggerFeature : DialogueFeatureBase
    {
        protected override void OnStartDialogue(string interactionName)
        {
            Debug.Log($"Dialogue started: {interactionName}");
        }
        
        protected override void OnStartNPCResponse()
        {
            Debug.Log("NPC response started");
        }
        
        protected override void OnEndNPCResponse()
        {
            Debug.Log("NPC response ended");
        }
        
        protected override void OnStartPlayerResponse(PlayerResponseOptions playerResponses)
        {
            Debug.Log("Player response started");
        }
        
        protected override void OnEndPlayerResponse(PlayerResponse playerResponse)
        {
            Debug.Log($"Player response ended: {playerResponse}");
        }
        
        protected override void OnShowDialogueLine(DialogueLine dialogueLine)
        {
            Debug.Log($"Dialogue line shown: {dialogueLine}");
        }
        
        protected override void OnEndDialogue()
        {
            Debug.Log("Dialogue ended");
        }
    }
}