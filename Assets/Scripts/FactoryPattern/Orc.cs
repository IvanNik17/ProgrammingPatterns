using UnityEngine;

public class Orc : Enemy
{


    public override void Spawn() 
    { 
        Debug.Log("Orc spawned!"); 
    }

    public override void Attack()
    {
        Debug.Log("Orc attacks!");
    }
}
