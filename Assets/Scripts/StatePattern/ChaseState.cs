using UnityEngine;

public class ChaseState : EnemyBaseState
{
    public ChaseState(EnemyController currentContext) : base(currentContext) { }

    public override void EnterState()
    {
        Debug.Log("System: Target Spotted!");
    }

    public override void UpdateState()
    {
        // Move toward player
        Vector3 dir = (enemyControl.player.position - enemyControl.transform.position).normalized;
        enemyControl.transform.position += dir * (enemyControl.moveSpeed * 2f) * Time.deltaTime;

        // Lose player check
        if (Vector3.Distance(enemyControl.transform.position, enemyControl.player.position) > enemyControl.detectionRange)
        {
            enemyControl.SwitchState(new PatrolState(enemyControl));
        }
    }

    public override void ExitState() 
    {
        Debug.Log("System: Enemy Lost!");
    }
}
