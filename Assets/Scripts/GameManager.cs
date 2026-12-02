using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;
    public int totalEnemies;

    [Header("Coins")]
    public int totalCoins;          // set manually in Inspector per level
    private int collectedCoins = 0;

    void Awake()
    {
        instance = this;
    }

    void Start()
    {
        Time.timeScale = 1f;
        totalEnemies = GameObject.FindGameObjectsWithTag("Enemy").Length;
        collectedCoins = 0;
        Debug.Log("Coins needed: " + totalCoins);
    }

    public void EnemyKilled()
    {
        totalEnemies--;
        Debug.Log("Enemies left: " + totalEnemies);
    }

    public void CoinCollected()
    {
        collectedCoins++;
        Debug.Log("Coins: " + collectedCoins + "/" + totalCoins);

        if (collectedCoins >= totalCoins)
        {
            Debug.Log("All coins collected! Loading next level...");
            Invoke("LoadNextLevel", 2f);
        }
    }

    public void LoadNextLevel()
    {
        Time.timeScale = 1f;
        int next = SceneManager.GetActiveScene().buildIndex + 1;

        if (next < SceneManager.sceneCountInBuildSettings)
            SceneManager.LoadScene(next);
        else
            SceneManager.LoadScene(0);
    }

    public void RestartLevel()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void GoToMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(0);
    }
}