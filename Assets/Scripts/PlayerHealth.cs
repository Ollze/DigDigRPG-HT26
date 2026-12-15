
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.Collections;

public class PlayerHealth : MonoBehaviour
{

    public float maxHealth = 100f;

    private float currentHealth;
    private bool isDead = false;

    void Start()//Spelarens hälsa
    {
        Time.timeScale = 1f;

        currentHealth = maxHealth;
        isDead = false;
    }

    public void TakeDamage(float damage)//Spelaren tar skada
    {
        if (isDead)
            return;

        currentHealth -= damage;

        Debug.Log("Player Health: " + currentHealth);

       
        if (currentHealth <= 0)//spelaren dör när hälsa är 0
        {
            Die();
        }
    }

    
    void Die()//Spelaren dör
    {
        isDead = true;

        currentHealth = 0;

    
        //pausa spelet
        Time.timeScale = 0f;
    }

    public void Respawn()
    {
        //starta tiden innan scenen startas
        Time.timeScale = 1f;

        //ladda om hela scenen
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}

