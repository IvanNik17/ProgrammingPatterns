using UnityEngine;

public class PatrolState : EnemyBaseState
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    public PatrolState(EnemyController currentContext) : base(currentContext) { }

    public override void EnterState()
    {
        Debug.Log("System: Patrol Started");
    }

    public override void UpdateState()
    {

        float randomX = Random.Range(-1, 1);
        float randomY = Random.Range(-1, 1);

        Vector2 randomDirection = new Vector2(randomX, randomY);

        enemyControl.transform.Translate(randomDirection * enemyControl.moveSpeed * Time.deltaTime);

        // Check for player
        if (Vector3.Distance(enemyControl.transform.position, enemyControl.player.position) < enemyControl.detectionRange)
        {
            enemyControl.SwitchState(new ChaseState(enemyControl));
        }
    }

    public override void ExitState() { }
}
