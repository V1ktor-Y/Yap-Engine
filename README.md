# Format
The json is stored as a Dictionary<string, List< DialogueLine >>

# Usage
* Getting the lines from the json
    * To get the lines use the line's KEY(id), you will have a List of DialogueLine. Afterwards use said list in the constructor of Dialogue instance.
* Using in engine
    * Create an empty and attach the DialogueManager script.
    * In your own script, use the DialogueManager.Instance.EnterDialogue(string dialogueId) function with the appropriate dialogueId.