using Unity.Mathematics;
using UnityEngine;

public class NextLevel : MonoBehaviour
{
    public string NextLevelName;

    public void LoadNextScene()
    {
        // Save coins before loading next level
        Movements player = FindFirstObjectByType<Movements>();
        if (player != null)
        {
            player.SavedVars();
            player.starterCoins = player.coins;
            if(player.hasGun) player.gunSprite.SetActive(true);
            else player.gunSprite.SetActive(false);
            if(player.HasPowerUp) player.maxjumps = 2;
        }
        
        UnityEngine.SceneManagement.SceneManager.LoadScene(NextLevelName);
        Time.timeScale = 1;
    }
}
