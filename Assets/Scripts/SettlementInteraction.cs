using TMPro;
using UnityEngine;

public class SettlementInteraction : MonoBehaviour
{
    private TextMeshProUGUI enterText;
    public bool playerInRange = false;
    public GameObject settlementUI;
    public DeliveryUI deliveryUIScript;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        enterText = GameObject.Find("EnterSettleMentText").GetComponent<TextMeshProUGUI>();
        enterText.gameObject.SetActive(false);
        if(deliveryUIScript == null && GetComponent<DeliveryUI>() != null) { deliveryUIScript = GetComponent<DeliveryUI>(); }
        else { Debug.LogError(gameObject.name + " Couldn't Find DeleveryUI Script"); }
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player")) {print("player entered " + gameObject.name + " range"); enterText.gameObject.SetActive(true); }
        playerInRange = true;
    }
    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player")) { print("player exited " + gameObject.name + " range"); enterText.gameObject.SetActive(false); }
        playerInRange = false;
    }
    public void SettlementUIAcitve(bool active)
    {
        //settlementUI.SetActive(active);
        if(deliveryUIScript != null) { deliveryUIScript.QuestFinished(); }
        else { Debug.LogError("Cant find delivery UI Script on: " + gameObject.name); }
        
        Time.timeScale = active ? 0f : 1f;
    }
}
