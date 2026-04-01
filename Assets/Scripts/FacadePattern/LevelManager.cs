using UnityEngine;

public class LevelManager : MonoBehaviour
{
    public void Initialize()
    {
        Debug.Log("Level Manager Setting Up");

    }

    public void LoadInitialLevel(string levelName)
    {
        Debug.Log($"Loading level: {levelName}");
        Camera.main.backgroundColor = Color.black;

    }


}
