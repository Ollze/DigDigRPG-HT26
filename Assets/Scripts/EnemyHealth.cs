using UnityEngine;

public class NPCHealth : MonoBehaviour
{
    public float health = 100f;
    public Transform player;
    public void TakeDamage(float damage)//Npc tar skada och förstörs vid 0hp
    {
        health -= damage;
        Debug.Log("NPC Health: " + health);

        if (health <= 0)
        {
            Destroy(gameObject);
        }
    }

    private void Awake()//hitta playerhealth
    {
        player = FindAnyObjectByType<PlayerHealth>().gameObject.transform;
    }
}