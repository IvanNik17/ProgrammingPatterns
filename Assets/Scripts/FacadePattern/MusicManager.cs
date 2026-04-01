using UnityEngine;

public class MusicManager : MonoBehaviour
{
    

    public void Initialize()
    {
        Debug.Log("Music Manager Setting Up");

    }

    public void PlayMusic(AudioSource backgroundMusic)
    {
        backgroundMusic.Play();

    }
}
