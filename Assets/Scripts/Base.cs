using TMPro;
using UnityEngine;

public class Base : SettlementInteraction
{
    public GameObject settlementUI;
    public DeliveryUI deliveryUIScript;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        enterText = GameObject.Find("EnterSettleMentText").GetComponent<TextMeshProUGUI>();
        
        if (deliveryUIScript == null && GetComponent<DeliveryUI>() != null) { deliveryUIScript = GetComponent<DeliveryUI>(); }
        else { Debug.LogError(gameObject.name + " Couldn't Find DeleveryUI Script"); }
    }
    private void Awake()
    {
        enterText.gameObject.SetActive(false);
    }

    public void SettlementUIAcitve(bool active)
    {
        //settlementUI.SetActive(active);
        if (deliveryUIScript != null) { deliveryUIScript.QuestFinished(); }
        else { Debug.LogError("Cant find delivery UI Script on: " + gameObject.name); }

        Time.timeScale = active ? 0f : 1f;
    }
}
