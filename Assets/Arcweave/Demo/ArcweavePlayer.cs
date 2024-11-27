using UnityEngine;
using Arcweave.Project;
using Dialogue;
using System.Collections.Generic;

namespace Arcweave
{
    ///This is not required to utilize an arweave project but can be helpful for some projects as well as a learning example.
    public class ArcweavePlayer : DialogueProviderBase
    {
        // create a dictionary full of Arcweave Project assets for each conversation
        [SerializeField] Dictionary<string, ArcweaveProjectAsset> dialogue_projects;

        //Delegates for the events.
        public delegate void OnProjectStart(Project.Project project);
        public delegate void OnProjectFinish(Project.Project project);
        public delegate void OnElementEnter(Element element);
        public delegate void OnElementOptions(Options options, System.Action<int> next);
        public delegate void OnWaitingInputNext(System.Action next);

        public const string SAVE_KEY = "arcweave_save";

        private Arcweave.ArcweaveProjectAsset aw;

        private bool autoStart = false;

        private Element currentElement;

        // lists for the dialogue sequences and player responses
        private List<DialogueLine> lines;
        private PlayerResponseOptions responses;
        private bool paused = false;

        //events that that UI (or otherwise) can subscribe to get notified and act accordingly.
        public event OnProjectStart onProjectStart;
        public event OnProjectFinish onProjectFinish;
        public event OnElementEnter onElementEnter;
        public event OnElementOptions onElementOptions;
        public event OnWaitingInputNext onWaitInputNext;

        //...
        void Start() { if ( autoStart ) PlayProject(); }

        //...
        public void PlayProject() {

            // assign the current arcweave project we need to access (the type of conversation it is)
            aw = dialogue_projects["choice"];
            if ( aw == null ) {
                Debug.LogError("There is no Arcweave Project assigned in the inspector of Arcweave Player");
                return;
            }

            aw.Project.Initialize();
            if ( onProjectStart != null ) onProjectStart(aw.Project);

            // create new lists for the dialogue lines and responses
            lines = new List<DialogueLine>();
            responses = new PlayerResponseOptions();

            Next(aw.Project.StartingElement);
        }

        ///Moves to the next element through a path
        void Next(Path path) {
            path.ExecuteAppendedConnectionLabels();
            Next(path.TargetElement);
        }

        ///Moves to the next/an element directly
        void Next(Element element) {
            currentElement = element;

            // add the current element text to the list of lines
            DialogueLine dialogueLine = new DialogueLine();
            dialogueLine.Text = element.RawContent;
            GetSpeaker(dialogueLine);
            lines.Add(dialogueLine);

            currentElement.Visits++;
            if ( onElementEnter != null ) onElementEnter(element);
            var currentState = currentElement.GetOptions();
            if ( currentState.hasPaths ) {
                if ( currentState.hasOptions ) {
                    if ( onElementOptions != null ) {

                        if (!paused)
                        {
                            Save();
                            paused = true;
                            return;
                        }
                        else
                        {
                            paused = false;
                            onElementOptions(currentState, (index) => Next(currentState.Paths[index]));
                        }
                        
                    }
                    return;
                }

                if ( onWaitInputNext != null ) onWaitInputNext(() => Next(currentState.Paths[0]));
                return;
            }
            currentElement = null;
            if ( onProjectFinish != null ) onProjectFinish(aw.Project);
        }

        ///----------------------------------------------------------------------------------------------

        ///Save the current element and the variables.
        public void Save() {
            var id = currentElement.Id;
            var variables = aw.Project.SaveVariables();
            PlayerPrefs.SetString(SAVE_KEY+"_currentElement", id);
            PlayerPrefs.SetString(SAVE_KEY+"_variables", variables);
        }

        ///Loads the prviously current element and the variables and moves Next to that element.
        public void Load() {
            var id = PlayerPrefs.GetString(SAVE_KEY+"_currentElement");
            var variables = PlayerPrefs.GetString(SAVE_KEY+"_variables");
            var element = aw.Project.ElementWithId(id);
            aw.Project.LoadVariables(variables);
            Next(element);
        }

        // Dialogue Provider Base methods
        public override void StartInteraction(string interactionName)
        {
            // get the new interaction and clear the current queue of dialogue lines
            aw = dialogue_projects[interactionName];
            lines.Clear();

            if (aw == null)
            {
                Debug.LogError("There is no Arcweave Project assigned to this conversation type");
                return;
            }

            aw.Project.Initialize();
            if (onProjectStart != null) onProjectStart(aw.Project);
            Next(aw.Project.StartingElement);
        }
        public override bool HasMoreDialogue()
        {
            var currentState = currentElement.GetOptions();
            return currentState.hasPaths;
        }
        public override List<DialogueLine> GetDialogueLines()
        {
         
            Next(aw.Project.StartingElement);
            return lines;
        }
        public override PlayerResponseOptions GetPlayerResponseOptions()
        {
            int index = 0;

            while(index < 3)
            { 
                PlayerResponse response = new PlayerResponse();
                response.Text = currentElement.GetOptions().Paths[index].TargetElement.RawContent;
                responses.Responses.Add(response);
                index++;
            }

            return responses;
            
        }
        public override void SelectPlayerResponse(PlayerResponse response)
        {
            // depending on the conversation type, save the player's response to the input strings inside the conversation
            aw.Project.SetVariable("input", response.Text);
            Load();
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