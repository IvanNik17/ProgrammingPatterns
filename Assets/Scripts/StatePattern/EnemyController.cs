using UnityEngine;

public class EnemyController : MonoBehaviour
{
    private EnemyBaseState _currentState;

    public Transform player;
    public float moveSpeed = 2f;
    public float detectionRange = 5f;

    public string currentVisibleState;

    void Start()
    {
        
        SwitchState(new PatrolState(this)); //starts by walking around
    }

    void Update()
    {
        //_currentState?.UpdateState();

        if (_currentState != null)
        {
            _currentState.UpdateState();
        }
    }

    public void SwitchState(EnemyBaseState newState)
    {
        if (_currentState != null)
        {
            _currentState.ExitState();
        }
        _currentState = newState;

        currentVisibleState = newState.GetType().Name;
        _currentState.EnterState();
    }
}
