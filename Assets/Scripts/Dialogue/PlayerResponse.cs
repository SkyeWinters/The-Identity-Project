using System;

namespace Dialogue
{
    [Serializable]
    public class PlayerResponse
    {
        public string Text;
        
        public override string ToString()
        {
            return Text;
        }
    }
}