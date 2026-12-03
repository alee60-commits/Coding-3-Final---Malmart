using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using System.Collections.Generic;
public class PhoneManager : MonoBehaviour
{
    [System.Serializable]
    public struct Events
    {
        public UnityEvent OnNewNPC;
        public UnityEvent OnCompletion;
        public UnityEvent OnFail;
    }
    public Events events;
    [System.Serializable]
    public struct References
    {
        public GameManager gameManager;
        public NPCAnger angerManager;
        public DialogueManager PhoneDialogue;
        public GameObject PhoneButton;
        public List<GameObject> allButtons;
    }
    public References references;

    private PhoneTarget selectedTarget;
    public void Start()
    {
        for(int i = 0; i < references.allButtons.Count; i++)
        {
            int cashedIndex = i;
            references.allButtons[cashedIndex].GetComponent<Button>().enabled = true;
            references.allButtons[cashedIndex].GetComponent<Button>().onClick.AddListener(() => ButtonClicked(references.allButtons[cashedIndex].GetComponent<MapButton>().buttonData.address));
        }
    }
    public void NewNPC(InGameEvent newNPC)
    {
        selectedTarget = newNPC.phoneTarget;
        references.PhoneButton.GetComponent<Button>().interactable = true;
        references.PhoneDialogue.StartDialogue(newNPC);
        events.OnNewNPC?.Invoke();
    }

    public void ButtonClicked(PhoneTarget target)
    {
        if(target == selectedTarget)
        {
            Debug.Log("yay!");
            references.PhoneButton.GetComponent<Button>().interactable = false;
            references.gameManager.NPCCompleted(NPCType.Phone);
            events.OnCompletion?.Invoke();
        }

    }

}
