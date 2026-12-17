
using UnityEngine;

public class Spawner : MonoBehaviour
{
    //alla variablar
    public GameObject NPCGuy;

    public int maxSpawn = 10;
    public int currentSpawns = 0;
    public float delay = 5f;

    public Transform maxX;
    public Transform maxZ;
    public Transform spawnPosition;

    private float randomX;
    private float randomZ;

    public Quaternion Q;

    void Update()//Varje 2 sekunder så ska djuren spawnas på ett random ställe
    {
        if (currentSpawns < maxSpawn)
        {
            delay -= Time.deltaTime;

            if (delay <= 0)
            {
                SetRandomSpawnPoint();

                Instantiate(NPCGuy, spawnPosition.position, Q);

                currentSpawns++;
                delay = 2f;
            }
        }
    }

    private void SetRandomSpawnPoint()//Bestämmer området coh stället som NPC kan spawnas
    {
        //Hitta de minsta och största X värdena
        float minX = Mathf.Min(transform.position.x, maxX.position.x);
        float maxXValue = Mathf.Max(transform.position.x, maxX.position.x);

        //Hitta de minsta och största Z värdena
        float minZ = Mathf.Min(transform.position.z, maxZ.position.z);
        float maxZValue = Mathf.Max(transform.position.z, maxZ.position.z);

        //Välj slumpmässiga koordinater inom området
        randomX = Random.Range(minX, maxXValue);
        randomZ = Random.Range(minZ, maxZValue);

        //Flytta spawnPosition till den slumpmässiga platsen
        spawnPosition.position = new Vector3(randomX, spawnPosition.position.y, randomZ);

        //Slumpmässig rotation runt Y axeln
        Q = Quaternion.Euler(0, Random.Range(0f, 360f), 0);
    }
}
