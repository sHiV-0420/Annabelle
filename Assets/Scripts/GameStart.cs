using UnityEngine;

public class GameStartFix : MonoBehaviour
{
    void Start()
    {
        Time.timeScale = 1f; // 🔥 RESET GAME SPEED
    }
}