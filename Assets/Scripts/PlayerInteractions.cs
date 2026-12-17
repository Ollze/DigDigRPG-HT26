using System.Threading;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInteractions : MonoBehaviour
{
    private Base currentBase;
    private Supplier currentSupplier;
    public bool UIopen;
    // Update is called once per frame
    void Update()
    {
        if (Mouse.current.leftButton.wasPressedThisFrame && !UIopen)
        {
            MouseLocked(true);
        }

        if (Keyboard.current.escapeKey.wasPressedThisFrame&& !UIopen)
        {
            MouseLocked(false);
        }

        if(Keyboard.current.eKey.wasPressedThisFrame)
        {
            if(currentBase != null && currentBase.playerInRange)
            {
                print("pressed E on settlement");
                if (currentBase.settlementUI.activeSelf)
                {
                    print("Deactivating Settlement UI");
                    currentBase.SettlementUIAcitve(false);
                }
                else
                {
                    currentBase.SettlementUIAcitve(true);
                }
            }
            if(currentSupplier != null && currentSupplier.playerInRange)
            {
                print("Player Pressed E on " + gameObject.name);
            }
            
        }

    }
    private void OnTriggerEnter(Collider other)
    {
        print("player in range of " + other.name);
        if (other.CompareTag("Settlement"))
        {
            currentBase = other.GetComponent<Base>();
        }
        if (other.CompareTag("Supplier"))
        {
            currentSupplier = other.GetComponent<Supplier>();
        }
    }
    private void OnTriggerExit(Collider other)
    {
        print("player out of range from " + other.name);
        if (other.CompareTag("Settlement")|| other.CompareTag("Supplier"))
        {
            currentBase = null;
            currentSupplier = null;
        }
        
    }
    public void MouseLocked(bool locked)
    {

        Cursor.lockState = locked ? CursorLockMode.Locked: CursorLockMode.None;
        Cursor.visible = !locked;
        if(!locked && UIopen) { UIopen = false; }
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
