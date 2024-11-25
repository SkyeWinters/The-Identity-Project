using System;
using System.Collections.Generic;
using UnityEngine;

namespace Dialogue
{
    public class ChoicesDisplayDialogueFeature : DialogueFeatureBase
    {
        [SerializeField] private GameObject _display;
        [SerializeField] private List<ChoiceDisplay> _choiceBoxes;

        protected override void Reset()
        {
            base.Reset();
            _display = transform.GetChild(0).gameObject;
            _choiceBoxes = new List<ChoiceDisplay>(transform.GetChild(0).GetComponentsInChildren<ChoiceDisplay>());
        }

        private void Start()
        {
            _display.SetActive(false);
            _choiceBoxes.ForEach(x => x.Hide());
        }

        protected override void OnStartPlayerResponse(PlayerResponseOptions playerResponses)
        {
            base.OnStartPlayerResponse(playerResponses);
            _display.SetActive(true);
            for (int i = 0; i < playerResponses.Responses.Count; i++)
            {
                _choiceBoxes[i].SetChoice(playerResponses.Responses[i].Text, OnChoiceSelected);
            }
        }
        
        private void OnChoiceSelected(ChoiceDisplay choiceDisplay)
        {
            _dialogueManager.SelectOption(_choiceBoxes.IndexOf(choiceDisplay));
        }

        protected override void OnEndPlayerResponse(PlayerResponse playerResponse)
        {
            base.OnEndPlayerResponse(playerResponse);
            _display.SetActive(false);
            _choiceBoxes.ForEach(x => x.Hide());
        }
    }
}