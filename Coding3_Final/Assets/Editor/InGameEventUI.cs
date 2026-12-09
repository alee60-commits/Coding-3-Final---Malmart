using UnityEngine;
using UnityEditor;

[CustomEditor(typeof(InGameEvent))]
public class InGameEventUI : Editor
{
    [SerializeField]
    private InGameEvent inspectedEvent;
    [SerializeField]
    private SerializedProperty groceryList;
    [SerializeField]
    private SerializedProperty LegislatureList;

    [SerializeField]
    private SerializedProperty npcSprite;
    [SerializeField]
    private SerializedProperty conditionalEvents;
    [SerializeField]
    private SerializedProperty additionalEvents;
    [SerializeField]
    private SerializedProperty phoneTarget;
    [SerializeField]
    private SerializedProperty eventType;
    private void OnEnable()
    {
        serializedObject.Update();
        groceryList = serializedObject.FindProperty("groceryList");

        LegislatureList = serializedObject.FindProperty("legislatureStack");
        npcSprite = serializedObject.FindProperty("NPCImage");
        conditionalEvents = serializedObject.FindProperty("CompletionKeys");
        additionalEvents = serializedObject.FindProperty("OnComplete");
        phoneTarget = serializedObject.FindProperty("phoneTarget");
        eventType = serializedObject.FindProperty("eventType");
    }
    private void OnDisable()
    {
        serializedObject.ApplyModifiedProperties();
    }
    public override void OnInspectorGUI()
    {
        serializedObject.Update();
        inspectedEvent = target as InGameEvent;
        GUILayout.Label("Event Type:");
        EditorGUILayout.PropertyField(eventType, true);
        GUILayout.Space(20);
        switch (inspectedEvent.eventType)
        {
            case EventType.Wait:
                WaitMenu();
                break;
            case EventType.NPC:
                NPCMenu();
                break;
            case EventType.Lock:
                LockMenu();
                break;
            case EventType.Key:
                KeyMenu();
                break;
        }


        EditorGUILayout.PropertyField(additionalEvents, true);
        serializedObject.ApplyModifiedProperties();
    }

    private void WaitMenu()
    {
        inspectedEvent.npcType = (NPCType)EditorGUILayout.EnumPopup("Type:", inspectedEvent.npcType);
        inspectedEvent.waitTime = EditorGUILayout.FloatField("Time to Wait:", inspectedEvent.waitTime);
    }

    private void NPCMenu()
    {
        GUILayout.Label("NPC Info:", EditorStyles.boldLabel);
        inspectedEvent.NPCName = EditorGUILayout.TextField("Name:", inspectedEvent.NPCName);
        GUILayout.Space(10);
        inspectedEvent.npcType = (NPCType)EditorGUILayout.EnumPopup("Type:", inspectedEvent.npcType);

        if (inspectedEvent.npcType == NPCType.Grocery)
        {

            EditorGUILayout.PropertyField(groceryList, true);
            EditorGUILayout.PropertyField(npcSprite, true);
            // Push any changes back to the target object

            GUILayout.Space(10);
            GUILayout.Label("Dialogue Data:", EditorStyles.boldLabel);
            inspectedEvent.NPCFirstNodeName = EditorGUILayout.TextField("NPC First Node Name: ", inspectedEvent.NPCFirstNodeName);
        }
        else if (inspectedEvent.npcType == NPCType.Phone)
        {
            EditorGUILayout.PropertyField(phoneTarget, true);
            GUILayout.Space(10);
            GUILayout.Label("Dialogue Data:", EditorStyles.boldLabel);
            inspectedEvent.NPCFirstNodeName = EditorGUILayout.TextField("NPC First Node Name: ", inspectedEvent.NPCFirstNodeName);
        }
        else if (inspectedEvent.npcType == NPCType.Legislature)
        {
            EditorGUILayout.PropertyField(LegislatureList, true);
        }
        else if(inspectedEvent.npcType == NPCType.Bomb)
        {
            inspectedEvent.BombPressCount = EditorGUILayout.IntField(inspectedEvent.BombPressCount);
        }



        GUILayout.Space(10);
        GUILayout.Label("Anger Data:", EditorStyles.boldLabel);
        inspectedEvent.timeTillAngry = EditorGUILayout.FloatField("Time Till Angry: ", inspectedEvent.timeTillAngry);
        inspectedEvent.angryDamagePerSecond = EditorGUILayout.FloatField("Anger DPS: ", inspectedEvent.angryDamagePerSecond);
    }

    private void LockMenu()
    {
        inspectedEvent.npcType = (NPCType)EditorGUILayout.EnumPopup("Type:", inspectedEvent.npcType);
        EditorGUILayout.PropertyField(conditionalEvents, true);
    }

    private void KeyMenu()
    {
        inspectedEvent.npcType = (NPCType)EditorGUILayout.EnumPopup("Type:", inspectedEvent.npcType);
        inspectedEvent.NPCName = EditorGUILayout.TextField("Name:", inspectedEvent.NPCName);
    }
}
