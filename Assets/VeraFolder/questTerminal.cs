using UnityEngine;
using UnityEngine.InputSystem;

public class questTerminal : MonoBehaviour
{
    public GameObject terminalPanel;
    public PlayerInteractions playerScript;
    public bool terminalOpen;
    
    private bool beaverQuestDone = false;
    private bool ratQuestDone = false;
    private bool deerQuestDone = false;
    private bool horseQuestDone = false;
    public DeliveryUI[] deliveryScript;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        terminalPanel.gameObject.SetActive(false);
        terminalOpen = false;
}

    // Update is called once per frame
    void Update()
    {
        if (Keyboard.current.qKey.wasPressedThisFrame && terminalOpen)
        {
            print("Player pressed Q exiting terminal");
            playerScript.MouseLocked(true);
            terminalPanel.gameObject.SetActive(false);
            terminalOpen = false;
            playerScript.UIopen = false;
            return;
        }

        if (Keyboard.current.qKey.wasPressedThisFrame && !terminalOpen)
        {
            print("Player pressed Q opening terminal");
            playerScript.MouseLocked(false);
            terminalPanel.gameObject.SetActive(true);
            terminalOpen = true;
            playerScript.UIopen = true;
            return;
        }


        
        
    }

    public void BeaverQuest()
    {
        if (!beaverQuestDone)
        {
            print("hello");
            terminalPanel.gameObject.SetActive(false);
            terminalOpen = false;
            deliveryScript[0].TakeQuest();
            playerScript.MouseLocked(true);
        }
    }

    public void RatQuest()
    {
        deliveryScript[1].TakeQuest();
    }

    public void DeerQuest()
    {
        deliveryScript[2].TakeQuest();
    }

    public void HorseQuest()
    {
        deliveryScript[3].TakeQuest();
    }
}
