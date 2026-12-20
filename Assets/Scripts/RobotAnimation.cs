using System.Collections;
using Unity.Cinemachine;
using UnityEngine;

public class RobotAnimation : MonoBehaviour
{
    private Animator anim;
    private void Start()
    {
        anim = GetComponentInChildren<Animator>();
        Walking(true);
    }
    public void Walking(bool walking)
    {
        string walkOrNot = walking ? "StartWalking" : "StopWalking";
        anim.SetTrigger(walkOrNot);
    }
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.collider.CompareTag("Player")) { Walking(false); }
    }
}
