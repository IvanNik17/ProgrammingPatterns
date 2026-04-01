using UnityEngine;

public class AudioManager : MonoBehaviour
{

    private static AudioManager _instance; // the singleton instance - is private

    public static AudioManager Instance // getter to get the instance - public
    {
        get
        {
            return _instance;
        }
    }

    private void Awake()
    {
        if (_instance == null) // if no instance exists create it
        {
            _instance = this;
            DontDestroyOnLoad(gameObject); // Keep it alive across scenes - if you want to have the audio manager the same for example
        }
        
        else if (_instance != this) // if an instance already exists, destroy this one
        {
            Destroy(gameObject);
        }
    }

    public void PlaySound(AudioClip clip, Vector2 position)
    {
        AudioSource.PlayClipAtPoint(clip, position);
    }

}
