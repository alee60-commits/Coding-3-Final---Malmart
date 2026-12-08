using TMPro;
using UnityEngine;

public class WageReader : MonoBehaviour
{
    public string AdditionalText;
    public TextMeshProUGUI textDisplay;

    public PlayerManager playerManager => GameObject.FindAnyObjectByType<PlayerManager>();
    public void Update()
    {
        float wage = playerManager.GetWage();
        textDisplay.text = AdditionalText + (Mathf.Floor(wage*100f) / 100f).ToString();
    }
}
