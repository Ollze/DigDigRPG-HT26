using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInteractions : MonoBehaviour
{
    private SettlementInteraction currentSettlement;
    // Update is called once per frame
    void Update()
    {
        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }

        if (Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }

        if(Keyboard.current.eKey.wasPressedThisFrame)
        {
            if(currentSettlement != null && currentSettlement.playerInRange)
            {
                print("pressed E on settlement");
                if (currentSettlement.settlementUI.activeSelf)
                {
                    print("Deactivating Settlement UI");
                    currentSettlement.SettlementUIAcitve(false);
                }
                else
                {
                    currentSettlement.SettlementUIAcitve(true);
                }
            }
            
        }

    }
    private void OnTriggerEnter(Collider other)
    {
        print("player in range of " + other.name);
        if (other.CompareTag("Settlement"))
        {
            currentSettlement = other.GetComponent<SettlementInteraction>();
        }
        if (other.CompareTag("Supplier"))
        {
            currentSettlement = other.GetComponent<Supplier>();
        }
    }
    private void OnTriggerExit(Collider other)
    {
        print("player out of range from " + other.name);
        if (other.CompareTag("Settlement")|| other.CompareTag("Supplier"))
        {
            currentSettlement = null;
        }
        
    }
    /*
    private void OnCollisionEnter(Collision collision)
    {
        print("player in range of " + collision.collider.name);
        if (collision.collider.CompareTag("Settlement"))
        {
            currentSettlement = collision.collider.GetComponent<SettlementInteraction>();
        }
    }
    private void OnCollisionExit(Collision collision)
    {
        print("player out of range from " + collision.collider.name);
        if (collision.collider.CompareTag("Settlement"))
        {
            currentSettlement = null;
        }
    }
    */
}
