using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class LegislatureToggleUp : MonoBehaviour, IPointerEnterHandler
{
    //event to trigger screen moving up, mouse zone switching
    public UnityEvent legisUp;
    public GameObject bgHolder;
    public Transform targetTransform;
    public LegislatureToggleDown legisDown;
    public PhoneToggle phoneCheck;
    public int moveTime;

    public void Awake()
    {
        legisDown.legisDown.AddListener(EnableUpToggle);
        phoneCheck.panelOnScreen.AddListener(CheckPhone);
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        Debug.Log("Entered");
        MoveLegislatureUp();
    }

    public void CheckPhone(bool isUp)
    {
        //gameObject.GetComponent<Image>().enabled = !isUp;
    }
    
    public void EnableUpToggle()
    {
        gameObject.GetComponent<Image>().enabled = true;
    }
    
    public void MoveLegislatureUp()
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
        legisUp.Invoke();
        yield break;
    }
}
