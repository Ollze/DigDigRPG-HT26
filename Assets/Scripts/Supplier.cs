using TMPro;
using UnityEngine;

public class Supplier : SettlementInteraction
{
    private void Start()
    {
        enterText = GameObject.Find("EnterSettleMentText").GetComponent<TextMeshProUGUI>();
        
        print("Hello World");
    }
     
}
