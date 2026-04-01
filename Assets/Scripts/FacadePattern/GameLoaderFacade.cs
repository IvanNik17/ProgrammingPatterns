using UnityEngine;

public class GameLoaderFacade : MonoBehaviour
{
    [Header("Subsystems")]
    [SerializeField] private UIManager _ui;
    [SerializeField] private MusicManager _audio;
    [SerializeField] private LevelManager _level;

    [Header("Settings")]
    [SerializeField] private string _startingLevelName = "Space Wars";
    [SerializeField] private AudioSource backgroundMusic;

    public void StartGameFlow()
    {
        Debug.Log("--- FACADE: Executing Complex Startup Sequence ---");

        //Order of operations is guaranteed here, not spread out.
        _ui.Initialize();
        _audio.Initialize();
        _level.Initialize();

        // High-level commands that combine multiple steps
        _ui.HideLoadingScreen();
        _audio.PlayMusic(backgroundMusic);

        // Logic can be encapsulated (hiding the level name)
        _level.LoadInitialLevel(_startingLevelName);

        Debug.Log("--- FACADE: Startup Sequence Complete! ---");

        
    }
}
