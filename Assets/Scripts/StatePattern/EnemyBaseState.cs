using UnityEngine;

public abstract class EnemyBaseState
{
    protected EnemyController enemyControl;

    public EnemyBaseState(EnemyController currentContext)
    {
        enemyControl = currentContext;
    }

    public abstract void EnterState();
    public abstract void UpdateState();
    public abstract void ExitState();
}
