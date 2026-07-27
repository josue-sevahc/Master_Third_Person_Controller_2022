using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using MasterController.FSM.PlayerFSM;

public class PlayerStatus : MonoBehaviour
{
    public PlayerStateMachine stateMachine;
    public int health;
    public int maxHealth = 200;

    // Start is called before the first frame update
    void Start()
    {
        stateMachine = this.GetComponent<PlayerStateMachine>();
        health = maxHealth;
    }

    public void TakeDamage(int damage)
    {
        health -= damage;
    }

    public void HealthControll()
    {
        if (health <= 0)
        {
            Die();
        }
    }

    private void Die()
    {
        Debug.Log("Morreu - Game Over");
    }
}
