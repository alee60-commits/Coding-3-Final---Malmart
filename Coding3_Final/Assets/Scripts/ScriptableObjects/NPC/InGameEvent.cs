using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
[System.Serializable]
public enum EventType
{
    NPC,
    Lock,
    Key,
    Wait
}
[System.Serializable]
public enum NPCType
{
    Grocery,
    JustDialogue,
    Phone,
    Legislature,
    Bomb,
}
[System.Serializable]
public struct GroceryOrder
{
    public GroceryData groceryType;
    public int amount;
}
[System.Serializable]
public struct LegislatureOrder
{
    public LegislaturePiece legislaturePiece;
    public int amount;
}
[System.Serializable]
public enum PhoneTarget
{
    FoodAisle,
    CarAisle,
    Aisle321,
    Aisle4,
    MillitarySurplus,
    Aisle6,
    SadnessAisle
}
[CreateAssetMenu(fileName = "InGameEvent", menuName = "Scriptable Objects/InGameEvent")]
public class InGameEvent : ScriptableObject
{

    //Type of event
    [SerializeField]
    public EventType eventType;

    //CONDITIONAL EVENT
    [SerializeField]
    public List<InGameEvent> CompletionKeys;

    //WAIT EVENT
    [SerializeField]
    public float waitTime;

    //NPC STUFF
    [SerializeField]
    public NPCType npcType;
    [SerializeField]
    public string NPCName;
    [SerializeField]
    public Sprite NPCImage;
    [SerializeField]
    public List<GroceryOrder> groceryList;

    [SerializeField]
    public List<LegislatureOrder> legislatureStack;

    [SerializeField]
    public PhoneTarget phoneTarget;

    [SerializeField]
    public int BombPressCount;
    [SerializeField]
    public UnityEvent OnComplete;

    //DIALOGUE STUFF
    [SerializeField]
    public string NPCFirstNodeName;

    //PUNISHMENT STUFF
    [SerializeField]
    public float timeTillAngry;
    [SerializeField]
    public float angryDamagePerSecond;



}
