using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;
public class DialogueManager : MonoBehaviour//, Interactable
{
    [System.Serializable]
    public class DialogueSegment
    {
        public string subjectText;

        [TextArea]
        public string DialogueToPrint;
        public bool skippable;

        [Range(1f, 25f)]
        public float lettersPerSecond;
    }

    [SerializeField] private DialogueSegment[] DialogueSegments;
    [Space]
    [SerializeField] private TMP_Text SubjectText;
    [SerializeField] private TMP_Text BodyText;
    [SerializeField] private GameObject dialoguePanel;

    private int DialogueIndex;
    private bool PlayingDialogue;
    private bool Skip;

    public void StartDialogue()
    {
        if (DialogueSegments == null || DialogueSegments.Length == 0) return;

        DialogueIndex = 0;
        Skip = false;
        enabled = true;
        if (dialoguePanel) dialoguePanel.SetActive(true);
        StopAllCoroutines();
        StartCoroutine(playDialogue(DialogueSegments[DialogueIndex]));
    }
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Z))
        {
            Debug.Log(DialogueIndex + " from DialogueManager");
            if(DialogueIndex >= DialogueSegments.Length)
            {
                CloseDialogue();
                return;
            }

            if (!PlayingDialogue)
            {
                StartCoroutine(playDialogue(DialogueSegments[DialogueIndex]));
            }
            else
            {
                if (DialogueSegments[DialogueIndex].skippable)
                {
                    Skip = true;
                }
            }
        }
    }
    private IEnumerator playDialogue(DialogueSegment segment){
        PlayingDialogue = true;

        BodyText.SetText(string.Empty);
        SubjectText.SetText(segment.subjectText);
    
        float delay = 1f / segment.lettersPerSecond;
        Debug.Log(delay + " from DialogueManager");
        for (int i = 0; i < segment.DialogueToPrint.Length; i++)
        {
            if (Skip)
            {
                BodyText.SetText(segment.DialogueToPrint);
                Skip = false;
                break;
            }
            string chunkToAdd = string.Empty;
            chunkToAdd += segment.DialogueToPrint[i];
            if (segment.DialogueToPrint[i] == ' ' && i < segment.DialogueToPrint.Length - 1)
            {
                chunkToAdd = segment.DialogueToPrint.Substring(i, 2);
                i++;
            }
            BodyText.text += chunkToAdd;
            yield return new WaitForSeconds(delay);
        }
        PlayingDialogue = false;
        DialogueIndex++;
    }

    private void CloseDialogue()
    {
        dialoguePanel.SetActive(false);
        StopAllCoroutines();
        enabled = false;
        
    }
}

