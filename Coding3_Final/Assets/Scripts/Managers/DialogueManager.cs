using UnityEngine;
using UnityEngine.UI;
using Yarn.Unity;
using TMPro;
using System.Collections;
public class DialogueManager : MonoBehaviour
{
    public DialogueRunner dialogueRunner;

    public Image backgroundDisplay;
    public TextMeshProUGUI nameDisplay;
    public TextMeshProUGUI textDisplay;

    public GroceryManager groceryManager;

    [SerializeField] private InGameEvent currentNPC;
    public void ResetDialogue()
    {
        if(currentNPC != null)
        {
            StartDialogue(currentNPC);
        }
    }
    public void StartDialogue(InGameEvent data)
    {
        Debug.Log("Dialogue Started!");
        backgroundDisplay.enabled = true; 
        nameDisplay.enabled = true;
        textDisplay.enabled = true;

        nameDisplay.text = data.NPCName;
        currentNPC = data;
        StartCoroutine(BufferStart(data));
    }

    //Waits a frame to start a new dialogue in case the old one completes on the same frame.
    private IEnumerator BufferStart(InGameEvent data)
    {
        yield return new WaitForSeconds(0.1f);
        dialogueRunner.StartDialogue(data.NPCFirstNodeName);
    }
    public void DialogueComplete()
    {
        if(groceryManager != null)
        {
            groceryManager.CompleteDialogue();
        }
        dialogueRunner.Stop();
    }
}
