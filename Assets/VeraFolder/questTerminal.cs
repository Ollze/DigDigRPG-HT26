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
            playerScript.UIopen = false;
            terminalPanel.gameObject.SetActive(false);
            terminalOpen = false;
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }

        if (Keyboard.current.qKey.isPressed && !terminalOpen)
        {
            playerScript.UIopen = true;
            terminalPanel.gameObject.SetActive(true);
            terminalOpen = true;
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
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
