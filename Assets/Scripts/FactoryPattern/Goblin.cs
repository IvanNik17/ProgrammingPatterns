using UnityEngine;

public class Goblin : Enemy
{

    public override void Spawn() { 
        Debug.Log("Goblin spawned!");
    }

    public override void Attack()
    {
        Debug.Log("Goblin attacks!");
    }
}
