using System;
using UnityEngine;
using Arcweave.Project;
using Dialogue;
using System.Collections.Generic;
using System.Linq;

namespace Arcweave
{
    ///This is not required to utilize an arweave project but can be helpful for some projects as well as a learning example.
    public class ArcweavePlayer : DialogueProviderBase
    {
        public const string SAVE_KEY = "arcweave_save";
        
        // create a dictionary full of Arcweave Project assets for each conversation
        [SerializeField] Dictionary<string, ArcweaveProjectAsset> dialogue_projects;


        private ArcweaveProjectAsset aw;
        private Element currentElement;
        private bool _reachedEnd;

        // lists for the dialogue sequences and player responses
        private List<DialogueLine> lines;
        private PlayerResponseOptions responses;


        void Next(Path path)
        {
            path.ExecuteAppendedConnectionLabels();
            Next(path.TargetElement);
        }
        
        ///Moves to the next/an element directly
        void Next(Element element) {
            currentElement = element;
            
            if (element.Title.Equals("<p>exit the process</p>", StringComparison.CurrentCultureIgnoreCase)) 
            {
                _reachedEnd = true;
                return;
            }
            
            // add the current element text to the list of lines
            DialogueLine dialogueLine = new DialogueLine();
            
            currentElement.RunContentScript();
            dialogueLine.Text = element.RuntimeContent;
            dialogueLine.Label = element.Title.Replace("<p>", "").Replace("</p>", "");
            GetSpeaker(dialogueLine);
            lines.Add(dialogueLine);

            currentElement.Visits++;
            var currentState = currentElement.GetOptions();
            Debug.Log("Current State for " + currentElement.Title + ": " + currentState.hasPaths + " " + currentState.hasOptions);

            if ( currentState.hasPaths && !currentState.hasOptions ) 
            {
                Next(currentState.Paths[0]);
            }
        }

        // Dialogue Provider Base methods
        public override void StartInteraction(string interactionName)
        {
            // get the new interaction and clear the current queue of dialogue lines
            _reachedEnd = false;
            aw = dialogue_projects[interactionName];
            lines = new List<DialogueLine>();
            responses = new PlayerResponseOptions();

            if (aw == null)
            {
                Debug.LogError("There is no Arcweave Project assigned to this conversation type");
                return;
            }

            aw.Project.Initialize();
            currentElement = aw.Project.StartingElement;
        }
        
        public override bool HasMoreDialogue()
        {
            return !_reachedEnd;
        }
        
        public override List<DialogueLine> GetDialogueLines()
        {
            lines = new List<DialogueLine>();
            Next(currentElement);
            //Save();
            return lines;
        }
        
        public override PlayerResponseOptions GetPlayerResponseOptions()
        {
            responses.Responses = new List<PlayerResponse>();
            
            for (int i = 0; i <= 3; i++)
            { 
                var response = new PlayerResponse();
                response.Text = currentElement.GetOptions().Paths[i].label;
                responses.Responses.Add(response);
            }

            
            return responses;
            
        }
        public override void SelectPlayerResponse(int response)
        {
            var path = currentElement.GetOptions().Paths[response];
            path.ExecuteAppendedConnectionLabels();
            currentElement = path.TargetElement;
        }

        private void GetSpeaker(DialogueLine line)
        {
            if (aw.Project.name == "choice")
            {
                line.Speaker = "Rory";
            } else if (aw.Project.name == "keyword")
            {
                line.Speaker = "Jerald";
            } else if (aw.Project.name == "speech" || aw.Project.name == "item")
            {
                line.Speaker = "Vik";
            } else
            {
                line.Speaker = "Terry";
            }
        }
    }
}