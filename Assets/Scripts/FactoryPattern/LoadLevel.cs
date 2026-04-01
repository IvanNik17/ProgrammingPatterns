using System.Collections.Generic;
using UnityEngine;

public class LoadLevel : MonoBehaviour
{

    EnemyFactory factory;

    public string[] enemyTypes = { "Goblin", "Orc" };
    public int numEnemies = 5;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        factory = GetComponent<EnemyFactory>();

        for (int i = 0; i < numEnemies; i++)
        {
           GameObject enemy = factory.CreateEnemy(enemyTypes[Random.Range(0,enemyTypes.Length)]);


           enemy.GetComponent<Enemy>().Spawn();
           enemy.GetComponent<Enemy>().Attack();



        }

        
    }

}
