using TMPro;
using UnityEngine;

public class DialogueLines : MonoBehaviour
{
    [SerializeField] string[] timelineTextLines;
    [SerializeField] TMP_Text dialogueText;

    int currentLine = 0;

    void Start()
    {
        // عرض أول سطر عند بداية اللعبة
        if (timelineTextLines.Length > 0)
        {
            dialogueText.text = timelineTextLines[currentLine];
        }
    }

    public void NextDialogueLine()
    {
        // التأكد إننا ما خرجناش بره حدود المصفوفة
        if (currentLine < timelineTextLines.Length - 1)
        {
            currentLine++;
            dialogueText.text = timelineTextLines[currentLine];
        }
        else
        {
            Debug.Log("End of dialogue");
            // ممكن هنا تخفي الـ UI أو تعيد الحوار من الأول
        }
    }
}