using UnityEngine;
using UnityEngine.InputSystem;

public class SoundMaker : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    [SerializeField] private AudioClip swooshSound;

    public InputAction swooshAction;

    void OnEnable()
    {
        swooshAction.Enable();
    }

    void OnDisable()
    {
        swooshAction.Disable();
    }

    private void Update()
    {
        
        Swoosh();
    }

    private void Swoosh()
    {
        
        if (swooshAction.WasCompletedThisFrame())
        {

            Vector2 screenPos = Pointer.current.position.ReadValue();
            
            Vector3 worldPos = Camera.main.ScreenToWorldPoint(screenPos);
            worldPos.z = -10;
            Debug.Log(worldPos);
            AudioManager.Instance.PlaySound(swooshSound, worldPos); // Play the sound!
            
        }
            
    }
}
