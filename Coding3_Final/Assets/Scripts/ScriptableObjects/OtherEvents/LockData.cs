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

    public void CheckKeys(List<InGameEvent> allGatheredKeys)
    {
        bool allKeysFound = true;
        foreach (InGameEvent key in requiredKeys)
        {
            if (!allGatheredKeys.Contains(key))
            {
                allKeysFound = false;
                break;
            }
        }
        if (allKeysFound)
        {
            OnComplete?.Invoke();
        }
    }
}
