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
    public float waitTime;

    //NPC STUFF
    [SerializeField]
    public NPCType npcType;
    public string NPCName;
    public Sprite NPCImage;
    [SerializeField]
    public List<GroceryOrder> groceryList;

    [SerializeField]
    public List<LegislatureOrder> legislatureStack;

    [SerializeField]
    public PhoneTarget phoneTarget;

    public int BombPressCount;
    public UnityEvent OnComplete;

    //DIALOGUE STUFF
    public string NPCFirstNodeName;

    //PUNISHMENT STUFF
    public float timeTillAngry;
    public float angryDamagePerSecond;



}
