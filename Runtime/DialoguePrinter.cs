using System.Collections;
using UnityEngine;

public class DialoguePrinter : MonoBehaviour
{
    public void StartPrint(string text, float textSpeed)
    {
        StartCoroutine(printText(text, textSpeed));
    }

    public void StopPrinting()
    {
        StopAllCoroutines();
    }

    private static IEnumerator printText(string text, float textSpeed)
    {
        string currentText = "";
        foreach (char c in text.ToCharArray())
        {
            currentText += c;
            YapEngine.Instance.textBox.text = currentText;
            YapEngine.Instance.RenderCharacter();
            if (c == '.')
            {
                yield return new WaitForSeconds(3 * textSpeed);
            }
            else
            {
                yield return new WaitForSeconds(textSpeed);
            }
        }
    }
}