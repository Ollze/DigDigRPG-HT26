using TMPro;
using UnityEngine;

public class SettlementInteraction : MonoBehaviour
{
    private TextMeshProUGUI enterText;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        enterText = GameObject.Find("EnterSettleMentText").GetComponent<TextMeshProUGUI>();
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player")) { enterText.gameObject.SetActive(true); }
        
    }
    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player")) { enterText.gameObject.SetActive(false); }
    }
}
