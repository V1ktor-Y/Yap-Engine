using System;
using System.Reflection;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

[RequireComponent(typeof(DialoguePrinter))]
public class YapEngine : MonoBehaviour
{
    [Header("Event container")]
    [Tooltip("Drag the object that holds your command scripts here (e.g. Player, GameController)")]
    public GameObject commandTarget;

    [Header("Script Data")]
    [SerializeField] private string scriptsPath = "Assets/StreamingAssets/";
    public Language PlayerLanguage { get; set; } = Language.En;

    [Header("Text Box")]
    [SerializeField] private GameObject _dialogueBox;
    public TextMeshProUGUI textBox;
    public TextMeshProUGUI charName;
    public Image portrait;

    public event Action OnDialogueEnter;
    public event Action OnDialogueNext;
    public event Action OnDialogueExit;
    public event Action OnDialogueCharacterRender;

    private DialogueInstance _dialogueInstance;
    private DialoguePrinter _printer;
    private DialogueLine _line = null;

    public static YapEngine Instance { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this) Destroy(this);
        else Instance = this;
    }

    private void Start()
    {
        _dialogueBox.SetActive(false);
        _printer = GetComponent<DialoguePrinter>();
        //Load script
        DialogueParser.LoadScript(PlayerLanguage, scriptsPath);
    }

    public void EnterDialogue(string id)
    {
        _dialogueInstance = new(id, _printer);
        OnDialogueNext += _dialogueInstance.NextLine;
        OnDialogueEnter += _dialogueInstance.StartDialogue;
        OnDialogueExit += _dialogueInstance.EndDialogue;

        _dialogueBox.SetActive(true);

        OnDialogueEnter?.Invoke();
    }

    public void NextDialogue(InputAction.CallbackContext obj)
    {
        OnDialogueNext?.Invoke();
    }

    public void ExitDialogue()
    {
        _dialogueBox.SetActive(false);
        OnDialogueExit?.Invoke();
    }

    public void RenderCharacter()
    {
        OnDialogueCharacterRender?.Invoke();
    }

    internal void SetCurrentLine(DialogueLine line) => _line = line;

    public DialogueLine GetCurrentLine()
    {
        return _line;
    }

    public void TriggerEvent(string eventName, string[] eventParams)
    {
        if (String.IsNullOrWhiteSpace(eventName)) return;

        MonoBehaviour[] scripts = commandTarget.GetComponents<MonoBehaviour>();

        foreach (MonoBehaviour script in scripts)
        {
            if (script == null) continue;

            Type scriptType = script.GetType();
            MethodInfo method = scriptType.GetMethod(eventName);

            if (method == null)
            {
                continue;
            }

            ParameterInfo[] reqParams = method.GetParameters();

            if (eventParams.Length != reqParams.Length)
            {
                continue;
            }

            object[] finalParams = new object[reqParams.Length];

            for (int i = 0; i < reqParams.Length; i++)
            {
                try
                {
                    finalParams[i] = Convert.ChangeType(eventParams[i], reqParams[i].ParameterType);

                }
                catch
                {
                    Debug.LogError($"Param Type Mismatch: Could not convert '{eventParams[i]}' to {reqParams[i].ParameterType}");
                    return;
                }
            }
            method.Invoke(script, finalParams);
            return;
        }

        Debug.LogError($"Unable to find method {eventName}");
    }
}
