using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using Newtonsoft.Json;

[assembly: InternalsVisibleTo("com.viktory.yapengine.editor")]
internal class DialogueParser
{
    private static Dictionary<string, List<DialogueLine>> _script = new();
    private static string _jsonFilePath;


    internal static List<DialogueLine> GetLinesById(string dialogueId)
    {
        return _script[dialogueId];
    }

    // When loading player saved prefs OR player changes the language through the settings,
    // load the representive dialogue script
    // CONS: we story the entire script in memory from the get-go
    // PROS: we dont need to look through the json file every time we want to display text
    internal static void LoadScript(Language language, string directory)
    {
        _jsonFilePath = $"{directory}{language.ToCode()}_dialogue.json";
        if (!File.Exists(_jsonFilePath))
        {
            File.WriteAllText(_jsonFilePath, "{}");
        }
        string json = File.ReadAllText(_jsonFilePath);
        if (!String.IsNullOrWhiteSpace(json))
        {
            _script = JsonConvert.DeserializeObject<Dictionary<string, List<DialogueLine>>>(json);
        }
    }

    internal static void UpdateScript(string dialogueId, List<DialogueLine> lines, bool overwrite)
    {
        if (!overwrite && _script.GetValueOrDefault(dialogueId) != null)
        {
            throw new DialogueExistsException($"There is already a dialogueID {dialogueId} already exists.");
        }
        _script.Add(dialogueId, lines);
    }
    // run after running UpdateScript for every line to write to the json file
    internal static void SaveScript()
    {
        string json = JsonConvert.SerializeObject(_script, Formatting.Indented);
        File.WriteAllText(_jsonFilePath, json);
    }

    [Serializable]
    private class DialogueExistsException : Exception
    {
        internal DialogueExistsException(string message) : base(message)
        { }
    }
}