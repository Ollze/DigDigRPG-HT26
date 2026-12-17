using TMPro;
using UnityEngine;

public class Supplier : SettlementInteraction
{
    private void Start()
    {
        enterText = GameObject.Find("EnterSettleMentText").GetComponent<TextMeshProUGUI>();
        enterText.gameObject.SetActive(false);
        print("Hello World");
    }

}
