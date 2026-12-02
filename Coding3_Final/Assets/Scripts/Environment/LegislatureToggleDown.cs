using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class LegislatureToggleDown : MonoBehaviour, IPointerEnterHandler
{
    public UnityEvent legisDown;
    public GameObject bgHolder;
    public Transform targetTransform;
    public LegislatureToggleUp legisUp;
    public int moveTime;

    public void Awake()
    {
        legisUp.legisUp.AddListener(EnableDownToggle);
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        MoveLegislatureDown();
    }
    public void EnableDownToggle()
    {
        gameObject.GetComponent<Image>().enabled = true;
    }

    public void MoveLegislatureDown()
    {
        gameObject.GetComponent<Image>().enabled = false;
        StartCoroutine(MoveLegislature(bgHolder.transform.position, targetTransform.position));
    }
    
    IEnumerator MoveLegislature(Vector3 startPos, Vector3 endPos)
    {
        for (float i = 0; i < moveTime; i += Time.deltaTime * 5f)
        {
            bgHolder.transform.position = Vector3.Lerp(startPos, endPos, i);
            yield return null;
        }
        legisDown.Invoke();
        yield break;
    }
}
