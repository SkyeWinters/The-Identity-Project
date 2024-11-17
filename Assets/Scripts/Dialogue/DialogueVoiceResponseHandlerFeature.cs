namespace Dialogue
{
    public class DialogueVoiceResponseHandlerFeature : DialogueFeatureBase
    {
        private PlayerResponseOptions _playerResponses;
        private bool _playerResponding;
        
        protected override void OnStartPlayerResponse(PlayerResponseOptions playerResponses)
        {
            _playerResponses = playerResponses;
            _playerResponding = true;
        }
        
        protected override void OnEndPlayerResponse(PlayerResponse playerResponse)
        {
            _playerResponding = false;
        }

        private void ProcessVoiceResponse(string response)
        {
            if (!_playerResponding) return;
            
            var responseIndex = _playerResponses.Responses.FindIndex(r => r.Text == response);
            if (responseIndex == -1) return;
            
            _dialogueManager.SelectOption(responseIndex);
        }
    }
}