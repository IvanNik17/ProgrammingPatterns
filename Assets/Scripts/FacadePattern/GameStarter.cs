using UnityEngine;
using UnityEngine.InputSystem;

public class GameStarter : MonoBehaviour
{

    public GameLoaderFacade facade;
    public InputAction starterAction;

    void OnEnable()
    {
        starterAction.Enable();
    }

    void OnDisable()
    {
        starterAction.Disable();
    }


    void Update()
    {
        if (starterAction.WasPressedThisFrame())
        {
            facade.StartGameFlow();
        }
    }
}
