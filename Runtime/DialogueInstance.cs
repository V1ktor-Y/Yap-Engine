using System;
using UnityEngine;
internal class DialogueInstance
{
    private DialogueLine[] _lines;
    private int _currentLine = 0;
    private DialoguePrinter _printer;

    internal DialogueInstance(string dialogueID, DialoguePrinter printer)
    {
        _printer = printer;
        _lines = DialogueParser.GetLinesById(dialogueID).ToArray();
    }

    // The StartDialogue, NextDialogue and EndDialogue functions shouldn't be used outiright,
    // instead they should be called through the YapEngine Events.
    internal void StartDialogue()
    {
        _currentLine = 0;
        YapEngine.Instance.portrait.sprite = Resources.Load<Sprite>(_lines[_currentLine].portraitPath);
        YapEngine.Instance.charName.text = _lines[_currentLine].characterName;
        YapEngine.Instance.SetCurrentLine(_lines[_currentLine]);
        PlayDialogueEvent();
        _printer.StartPrint(_lines[_currentLine].text, _lines[_currentLine].textSpeed);
    }

    internal void NextLine()
    {
        //check if not finished printing
        if (YapEngine.Instance.textBox.text != _lines[_currentLine].text)
        {
            _printer.StopPrinting();
            YapEngine.Instance.textBox.text = _lines[_currentLine].text;
        }

        // jump to next dialogue line set
        else if (!String.IsNullOrWhiteSpace(_lines[_currentLine].nextDialogueId))
        {
            _lines = DialogueParser.GetLinesById(_lines[_currentLine].nextDialogueId).ToArray();

            if (_lines.Length == 0)
            {
                YapEngine.Instance.ExitDialogue();
            }
            _currentLine = 0;
            YapEngine.Instance.portrait.sprite = Resources.Load<Sprite>(_lines[_currentLine].portraitPath);
            YapEngine.Instance.charName.text = _lines[_currentLine].characterName;
            YapEngine.Instance.SetCurrentLine(_lines[_currentLine]);
            _printer.StartPrint(_lines[_currentLine].text, _lines[_currentLine].textSpeed);
            PlayDialogueEvent();
        } // continue current dialogue line set
        else if (_currentLine < _lines.Length - 1)
        {
            _currentLine++;

            YapEngine.Instance.portrait.sprite = Resources.Load<Sprite>(_lines[_currentLine].portraitPath);
            YapEngine.Instance.charName.text = _lines[_currentLine].characterName;
            YapEngine.Instance.SetCurrentLine(_lines[_currentLine]);
            _printer.StartPrint(_lines[_currentLine].text, _lines[_currentLine].textSpeed);
            PlayDialogueEvent();
        } // end dialogue
        else
        {
            YapEngine.Instance.ExitDialogue();
        }
    }

    internal void EndDialogue()
    {
        YapEngine.Instance.SetCurrentLine(null);
        YapEngine.Instance.OnDialogueEnter -= StartDialogue;
        YapEngine.Instance.OnDialogueNext -= NextLine;
        YapEngine.Instance.OnDialogueExit -= EndDialogue;
    }

    internal void PlayDialogueEvent()
    {
        YapEngine.Instance.TriggerEvent(_lines[_currentLine].eventName, _lines[_currentLine].eventParams);
    }

}

