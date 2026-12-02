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
    private void Awake()
    {
        for(int i = 0; i < references.allButtons.Count; i++)
        {
            references.allButtons[i].GetComponent<Button>().onClick.AddListener(() => ButtonClicked(references.allButtons[i].GetComponent<MapButton>().buttonData.address));
        }
    }
    public void NewNPC(InGameEvent newNPC)
    {
        references.PhoneButton.GetComponent<Button>().interactable = true;
        references.PhoneDialogue.StartDialogue(newNPC);
        events.OnNewNPC?.Invoke();
        selectedTarget = newNPC.phoneTarget;
    }
    public void ButtonClicked(PhoneTarget target)
    {
        if(target == selectedTarget)
        {
            events.OnCompletion?.Invoke();
        }

    }

}
