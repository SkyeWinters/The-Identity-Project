using System.Collections.Generic;
using Sirenix.OdinInspector;

namespace Dialogue
{
    public abstract class DialogueProviderBase : SerializedMonoBehaviour
    {
        public abstract void StartInteraction(string interactionName);
        public abstract bool HasMoreDialogue();
        public abstract List<DialogueLine> GetDialogueLines();
        public abstract PlayerResponseOptions GetPlayerResponseOptions();
        public abstract void SelectPlayerResponse(PlayerResponse response);
    }
}