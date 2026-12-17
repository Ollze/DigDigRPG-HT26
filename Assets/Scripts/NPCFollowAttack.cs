
using UnityEngine;

public class NPCFollowAttack : MonoBehaviour
{

    public Transform player;
    public Animator anim;

    public float attackRange = 2.5f;
    public float damage = 10f;
    public float attackCooldown = 2f;

    private float attackTimer = 0f;

    private void Awake()//Hitta PlayerHealth
    {
        player = FindAnyObjectByType<PlayerHealth>().gameObject.transform;
    }
    void Update()//Attackerar spelaren när den är tillräckligt nära, spelar även animtioner för attackera
    {
        if (player == null)
            return;

        float distance = Vector3.Distance(transform.position, player.position);


        if (attackTimer > 0)
        {
            attackTimer -= Time.deltaTime;
        }


        if (distance <= attackRange)
        {
            if (attackTimer <= 0)
            {
                Attack();

                attackTimer = attackCooldown;
            }
            anim.SetBool("IsAttacking", true);
        }
        else if (distance >= attackRange)
        {
            anim.SetBool("IsAttacking", false);
        }
    }

    void Attack()//Spelaren tar skada från attacken
    {
        PlayerHealth playerHealth =
            player.GetComponent<PlayerHealth>();

        if (playerHealth != null)
        {
            playerHealth.TakeDamage(damage);

            Debug.Log("NPC attacked player for " + damage + " damage!");
        }
    }
}

