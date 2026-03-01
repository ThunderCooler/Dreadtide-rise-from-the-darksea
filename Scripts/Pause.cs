using UnityEngine;
using UnityEngine.InputSystem;

public class Pause : MonoBehaviour
{
    public GameObject MenuUI;
    
    public void paused()
    {
        MenuUI.SetActive(false);
        Time.timeScale = 1;
    }
}
