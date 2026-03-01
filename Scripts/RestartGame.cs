using UnityEngine;

public class RestartGame : MonoBehaviour
{
    public void ReloadGame()
    {
        // Reset coins when restarting game
        PlayerPrefs.SetInt("SavedCoins", 0);
        PlayerPrefs.Save();
        Movements player = FindFirstObjectByType<Movements>();
        if (player != null)
        {
            player.starterCoins = 0;
        }
        
        UnityEngine.SceneManagement.SceneManager.LoadScene("Level1");
        Time.timeScale = 1;
    }
}
