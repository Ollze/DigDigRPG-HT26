using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FollowPlayer : MonoBehaviour
{
    
    public Transform player;

    
    public float followRange = 6f;
    public float followSpeed = 4f;
    public float stopDistance = 2f;
    private Vector3 lastPosition;

    public float wanderSpeed = 2f;
    public float wanderRadius = 8f;
    public float waitTime = 2f;

   
    public bool facePlayer = true;

    private Rigidbody rb;

    private Vector3 startingPosition;
    private Vector3 wanderTarget;

    private float waitTimer;
    private bool isWaiting;

    public Animator anim;
    void Start()//NPC ska vandra runt i början
    {
        rb = GetComponent<Rigidbody>();//skaffa rigidbody komponent
        player = FindAnyObjectByType<PlayerHealth>().gameObject.transform;//Hitta playerhealth
        startingPosition = transform.position;



        rb.useGravity = true;

        rb.constraints =
        RigidbodyConstraints.FreezeRotation;

        ChooseNewWanderTarget();

        lastPosition = rb.position;
    }

    void FixedUpdate()//NPC ska gå mot m    ig, annars vandra omkring, Startar gå animationen
    {
        float movementSpeed = (rb.position - lastPosition).magnitude / Time.fixedDeltaTime;

        anim.SetFloat("Move", movementSpeed);

        lastPosition = rb.position;

        if (player == null)
            return;

        float distance = Vector3.Distance(transform.position,player.position);


       

        if (distance <= followRange)
        {
            FollowPlayerTarget(distance);
        }
        else
        {
            Wander();
        }

        
        //motverkar så fysiken inte kastar iväg NPCn för jag hade en bug som kastade iväg han
        Vector3 velocity = rb.linearVelocity;

        velocity.y = 0f;

        //motverka galna hastigheter
        float maxSpeed = Mathf.Max(followSpeed, wanderSpeed);

        velocity.x = Mathf.Clamp(velocity.x,-maxSpeed,maxSpeed);

        velocity.z = Mathf.Clamp(velocity.z,-maxSpeed,maxSpeed);

        rb.linearVelocity = velocity;

       
    }


   
    
    

    void FollowPlayerTarget(float distance)//Följ spelaren 
    {
        //Stannar när den är nära nog
        if (distance <= stopDistance)
        {
            rb.linearVelocity = Vector3.zero;
            return;
        }

        Vector3 direction =
            player.position - transform.position;

        //den ska icke röra sig vertikalt
        direction.y = 0f;

        if (direction == Vector3.zero)
            return;

        direction.Normalize();

        //Rör sig mot spelaren
        Vector3 movement =
            direction *
            followSpeed *
            Time.fixedDeltaTime;

        rb.MovePosition(rb.position + movement);

        //titta mot spelaren
        if (facePlayer)
        {
            FaceDirection(direction);
        }
    }


   
    
  

    void Wander()//Vandrar omkring
    {
        //Väntar en stund innan den vandrar igen
        if (isWaiting)
        {
            rb.linearVelocity = Vector3.zero;

            waitTimer -= Time.fixedDeltaTime;

            if (waitTimer <= 0f)
            {
                isWaiting = false;
                ChooseNewWanderTarget();
            }

            return;
        }

        Vector3 direction = wanderTarget - transform.position;//Stället där den ska stanna

        direction.y = 0f;

        //Nådde platsen där han stannar
        if (direction.magnitude < 0.5f)
        {
            isWaiting = true;
            waitTimer = waitTime;

            rb.linearVelocity = Vector3.zero;

            return;
        }

        direction.Normalize();

        //Röra sig mot stället den vandrar mot
        Vector3 movement =
            direction *
            wanderSpeed *
            Time.fixedDeltaTime;

        rb.MovePosition(rb.position + movement);

        //Titta mot stället den ska vandra mot
        FaceDirection(direction);
    }


   
   

    void ChooseNewWanderTarget()//välj nästa ställe att vandra till
    {
        Vector2 randomPosition =
            Random.insideUnitCircle * wanderRadius;

        wanderTarget = new Vector3(startingPosition.x + randomPosition.x,transform.position.y,startingPosition.z + randomPosition.y);
    }


   
    
    

    void FaceDirection(Vector3 direction)
    {
        if (direction == Vector3.zero)
            return;

        Quaternion targetRotation = Quaternion.LookRotation(direction);

        transform.rotation = Quaternion.Slerp(transform.rotation,targetRotation,10f * Time.fixedDeltaTime);
    }
}

