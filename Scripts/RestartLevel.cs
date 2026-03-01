using UnityEngine;

public class RestartLevel : MonoBehaviour
{
    public void LoadCurrentLevel()
    {
        // Save coins before restarting current level
        Movements player = FindFirstObjectByType<Movements>();
        if (player != null)
        {
            player.coins = player.starterCoins;
        }
        
        UnityEngine.SceneManagement.SceneManager.LoadScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene().name);
        Time.timeScale = 1;
    }
}
