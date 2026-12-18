using TMPro;
using UnityEngine;

public class SettlementInteraction : MonoBehaviour
{
    public TextMeshProUGUI enterText;
    public bool playerInRange = false;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        enterText = GameObject.Find("EnterSettleMentText").GetComponent<TextMeshProUGUI>();
        
        if(enterText == null) { Debug.LogError(gameObject.name + " Cant find Enter Text"); }
        
    }
    private void Awake()
    {
        enterText.gameObject.SetActive(false);
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player")) {
            print("player entered " + gameObject.name + " range"); 
            enterText.gameObject.SetActive(true); }
            playerInRange = true;
    }
    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player")) {
            print("player exited " + gameObject.name + " range"); 
            enterText.gameObject.SetActive(false); }
            playerInRange = false;
    }
    
}
