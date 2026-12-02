using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class LockData : MonoBehaviour
{
    public UnityEvent OnComplete = new UnityEvent();
    public List<InGameEvent> requiredKeys;
    public void SetRequiredKeys(List<InGameEvent> newKeys)
    {
        if(newKeys != null)
        {
            requiredKeys = newKeys;
        }
    }

    public void CheckKeys(List<GameObject> allGatheredKeys)
    {
        List<InGameEvent> completedKeys = new List<InGameEvent>();
        completedKeys.AddRange(requiredKeys);
        foreach (GameObject keyObject in allGatheredKeys)
        {
            KeyData keyData = keyObject.GetComponent<KeyData>();
            if (keyData != null && completedKeys.Contains(keyData.key))
            {
                completedKeys.Remove(keyData.key);
            }
        }

        if(completedKeys.Count <= 0)
        {
            OnComplete?.Invoke();
        }
    }
}
