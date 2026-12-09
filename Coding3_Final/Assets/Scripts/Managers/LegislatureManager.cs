using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class LegislatureManager : MonoBehaviour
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
        
        public Transform SpawnPoint;
        public Transform positionUnderStamp;
    }
    public References references;

    public List<GameObject> activeLegislature;

    private bool MinigameEnabled;
    private bool cardUnderStack;
    private bool moving;

    private bool playerLooking = false;
    private void Start()
    {
        cardUnderStack = false;
    }
    public void NewNPC(InGameEvent newNPC)
    {
        Debug.Log("Legislature Started!");
        ResetMinigame();
        references.angerManager.NewNPC(newNPC);

        List<LegislatureOrder> newStack = newNPC.legislatureStack;
        MinigameEnabled = true;
        for(int i = 0; i < newStack.Count; i++)
        {
            for(int amount = 0; amount < newStack[i].amount; amount++)
            {
                GameObject newPaper = new GameObject();
                newPaper.transform.parent = references.SpawnPoint;
                newPaper.transform.position = references.SpawnPoint.position;
                newPaper.transform.rotation = Quaternion.identity;
                newPaper.AddComponent<RectTransform>();
                newPaper.transform.localScale = Vector3.one;
                newPaper.transform.name = newStack[i].legislaturePiece.name + (amount + 1).ToString();
                Image newImage = newPaper.AddComponent<Image>();
                newImage.sprite = newStack[i].legislaturePiece.image;
                
                newImage.raycastTarget = false;
                activeLegislature.Add(newPaper);
            }

        }
        cardUnderStack = false;
        MoveCardUnderStack();
        events.OnNewNPC?.Invoke();
    }

    [ContextMenu("Reset Minigame")]
    public void ResetMinigame()
    {
        references.angerManager.ResetAnger();
    }

    public void SetPlayerLooking(bool newValue)
    {
        playerLooking = newValue;
    }
    public void MoveCardUnderStack()
    {
        if(cardUnderStack || moving || activeLegislature.Count <= 0 || !playerLooking) return;

        StartCoroutine(moveTopCardToPosition());
    }
    private IEnumerator moveTopCardToPosition()
    {
        moving = true;
        GameObject topCard = activeLegislature[activeLegislature.Count - 1];
        for(int i = 0; i < 60; i++)
        {
            topCard.transform.position = Vector3.Lerp(topCard.transform.position, references.positionUnderStamp.position, i / 60f);
            yield return new WaitForSeconds(0.01f);
        }
        cardUnderStack = true;
        moving = false;
    }
    public void OnClick()
    {
        if (!MinigameEnabled || !cardUnderStack) return;
        if(activeLegislature.Count > 0)
        {
            GameObject activePiece = activeLegislature[activeLegislature.Count - 1];
            activeLegislature.Remove(activePiece);
            GameObject.Destroy(activePiece);
            cardUnderStack = false;
            if(activeLegislature.Count > 0)
            {
                MoveCardUnderStack();
            }
        }

        if(activeLegislature.Count <= 0)
        {
            CompleteNPC();
        }
    }
    public void CompleteNPC()
    {
        Debug.Log("Won NPC!");
        events.OnCompletion?.Invoke();
        ResetMinigame();
        references.gameManager.NPCCompleted(NPCType.Legislature);
    }
}
