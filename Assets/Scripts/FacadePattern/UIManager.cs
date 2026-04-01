using Unity.VisualScripting;
using UnityEngine;

public class UIManager : MonoBehaviour
{
    public GameObject fadeScreen;
    

    public void Initialize()
    {
        Debug.Log("UI Manager Setting Up");

    }

    public void ShowLoadingScreen()
    {
        fadeScreen.SetActive(true);

    }

    public void HideLoadingScreen()
    {
        fadeScreen.SetActive(false);

    }


}
