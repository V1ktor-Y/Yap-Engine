using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

class DialogueEditorWindow : EditorWindow
{
    [MenuItem("Tools/Script Writer")]
    public static void ShowWindow()
    {
        GetWindow<DialogueEditorWindow>("Script Writer");
    }
    private class DataContainer : ScriptableObject
    {
        public const string streamingAssetsPath = "Assets/StreamingAssets/";
        public bool overwrite = false;
        public string directory = "Dialogue";
        public Language language = Language.En;
        public string dialogueId = default;
        public List<DialogueLine> lines = new List<DialogueLine>();
    }

    SerializedObject serializedObject;
    SerializedProperty overwriteProperty;
    SerializedProperty directoryProperty;
    SerializedProperty dialogueIdProperty;
    SerializedProperty listProperty;
    SerializedProperty languageProperty;
    DataContainer dataContainer;

    private void OnEnable()
    {
        // Initialize the container and the SerializedObject
        dataContainer = ScriptableObject.CreateInstance<DataContainer>();
        serializedObject = new SerializedObject(dataContainer);

        // Input in the appropriate language, a list of DialogueLine with a specific dialogueId
        overwriteProperty = serializedObject.FindProperty("overwrite");
        directoryProperty = serializedObject.FindProperty("directory");
        dialogueIdProperty = serializedObject.FindProperty("dialogueId");
        listProperty = serializedObject.FindProperty("lines");
        languageProperty = serializedObject.FindProperty("language");
    }
    void OnGUI()
    {
        serializedObject.Update();

        GUILayout.Label("Settings", EditorStyles.boldLabel);
        EditorGUILayout.PropertyField(directoryProperty, new GUIContent("Script directory"), true);
        EditorGUILayout.PropertyField(languageProperty, new GUIContent("Language"), true);
        EditorGUILayout.PropertyField(overwriteProperty, new GUIContent("Overwrite existing dialogue"), true);
        EditorGUILayout.PropertyField(dialogueIdProperty, new GUIContent("Dialogue Id"), true);

        GUILayout.Space(20);
        GUILayout.Label("The actual dialogue", EditorStyles.boldLabel);
        EditorGUILayout.PropertyField(listProperty, new GUIContent("Lines"), true);

        serializedObject.ApplyModifiedProperties();

        GUILayout.Space(20);
        if (GUILayout.Button($"Add to {dataContainer.language.ToCode()} script"))
        {
            if (dataContainer.lines.Count == 0)
            {
                throw new BadDialogueException("No lines to input");
            }
            if (dataContainer.dialogueId == "")
            {
                throw new BadDialogueException("Invalid Dialogue Id");
            }

            if (dataContainer.directory[dataContainer.directory.Length - 1] != Path.DirectorySeparatorChar)
            {
                dataContainer.directory = String.Concat(dataContainer.directory, Path.DirectorySeparatorChar);
            }
            Directory.CreateDirectory(DataContainer.streamingAssetsPath);
            if (!String.IsNullOrWhiteSpace(dataContainer.directory))
            {
                Directory.CreateDirectory($"{DataContainer.streamingAssetsPath}{dataContainer.directory}");
            }

            foreach (DialogueLine line in dataContainer.lines)
            {
                if (line.portrait != null)
                {
                    line.portraitPath = StripPathString(AssetDatabase.GetAssetPath(line.portrait));
                }
                if (line.voice != null)
                {
                    line.voicePath = StripPathString(AssetDatabase.GetAssetPath(line.voice));
                }

            }
            DialogueParser.LoadScript(dataContainer.language, $"{DataContainer.streamingAssetsPath}{dataContainer.directory}");
            DialogueParser.UpdateScript(dataContainer.dialogueId, dataContainer.lines, dataContainer.overwrite);
            DialogueParser.SaveScript();
            Debug.Log($"Saved dialogue lines with id {dataContainer.dialogueId}");
            dataContainer.lines.Clear();
            dataContainer.dialogueId = default;
        }
    }

    private class BadDialogueException : Exception
    {
        public BadDialogueException(string message) : base(message)
        { }
    }

    private string StripPathString(string s)
    {
        if (Path.HasExtension(s))
        {
            s = s.Substring(0, s.LastIndexOf('.'));
        }
        string token = "Resources/";
        int index = s.LastIndexOf(token);

        return index == -1 ? s : s.Substring(index + token.Length);
    }

}
