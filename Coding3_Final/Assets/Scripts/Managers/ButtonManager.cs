using UnityEngine;
using UnityEngine.UI;

public class ButtonManager : MonoBehaviour
{
    public GameObject infoPanel;

    private void Awake()
    {
        InfoButtonToggle(false);
    }

    //button functionality to show game info
    public void InfoButtonToggle(bool active)
    {
        infoPanel.GetComponent<Image>().enabled = active;
        for (int i = 0; i < infoPanel.GetComponent<Transform>().childCount; i++)
        {
            infoPanel.GetComponent<Transform>().GetChild(i).gameObject.SetActive(active);
        }
    }
    
    //quit button functionality
    public void QuitButton()
    {
        Application.Quit();
    }
}
