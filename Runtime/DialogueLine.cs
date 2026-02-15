using System;
using Newtonsoft.Json;
using UnityEngine;

[Serializable]
public class DialogueLine
{
    public string text;
    [JsonIgnore] // because we cant simple serialize a sprite 
    public Sprite portrait;
    //instead we serialize the path
    [HideInInspector]
    public string portraitPath;
    public string characterName;
    [JsonIgnore]
    [Tooltip("Assosiates an audio clip with the given line. Can be used to give a character voice similiar to how it's done in Undertale/Animal Crossing by playing the sound at every character written by using the OnCharacterRender even in YapEngine")]
    public AudioClip voice;
    [HideInInspector]
    public string voicePath;
    public float textSpeed = 0.05f;
    public string nextDialogueId;
    // Event data
    public string eventName;
    public string[] eventParams;
}
