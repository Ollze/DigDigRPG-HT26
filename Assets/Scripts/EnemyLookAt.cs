
using UnityEngine;

public class LookAtPlayer : MonoBehaviour
{
    public Transform player;
    public float rotationSpeed = 5f;

    void Update()
    {
        if (player == null) return;

        Vector3 direction = player.position - transform.position;


        direction.y = 0f;

        if (direction.sqrMagnitude < 0.001f) return;

        //TItta mot spelaren
        Quaternion targetRotation = Quaternion.LookRotation(direction);

        //Rotera
        transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
    }
}