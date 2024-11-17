using System;
using System.Collections.Generic;

namespace Dialogue
{
    [Serializable]
    public class BasicDialogueScene
    {
        public List<NpcResponse> DialogueLines;
        public List<PlayerResponseOptions> PlayerResponses;
    }
}