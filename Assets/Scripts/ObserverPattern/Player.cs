using UnityEngine;
using System.Collections.Generic;
using System;
using UnityEngine.InputSystem.Processors;
using UnityEngine.InputSystem;
using System.Linq;


public class Player : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [SerializeField] private List<GameObject> observers = new List<GameObject>();

    private int health = 100;

    public InputAction shootAction;


    private void NotifyObservers(bool isDead = false)
    {
        foreach (var observer in observers)
        {
            observer.GetComponent<HealthObserver>().ChangeHeath(health,isDead);
        }
    }


    /// From here below is game logic

    public void TakeDamage(int damage)
    {
        health -= damage;
        if (health <= 0)
        {
            health = 0;
            // Notify observers of game over
            NotifyObservers(true);
        }
        else
        {
            NotifyObservers();
        }
    }

    // Heal the player and notify observers
    public void Heal(int amount)
    {
        health += amount;
        if (health > 100) health = 100;
        NotifyObservers();
    }

    void OnEnable()
    {
        shootAction.Enable();
    }

    void OnDisable()
    {
        shootAction.Disable();
    }

    void Update()
    {
        if (shootAction.WasCompletedThisFrame())
        {

            Vector2 screenPos = Pointer.current.position.ReadValue();
            Vector2 screenPosWorld = Camera.main.ScreenToWorldPoint(screenPos);
            Debug.Log(screenPosWorld);

            if (screenPosWorld.x > 0)
            {
                Heal(10);
            }
            else
            {
                TakeDamage(10);
            }


        }



    }

}
