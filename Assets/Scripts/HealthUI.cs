using UnityEngine;
using UnityEngine.UI;

public class HealthUI : MonoBehaviour
{
    private Slider slider;
    private PlayerHealth playerHealth;

    void Start()
    {
        slider = GetComponent<Slider>();
        playerHealth = FindObjectOfType<PlayerHealth>();

        Debug.Log("HealthUI slider: " + slider);
        Debug.Log("HealthUI playerHealth: " + playerHealth);

        if (playerHealth != null)
        {
            slider.maxValue = playerHealth.maxHealth;
            slider.value = playerHealth.currentHealth;
        }
    }

    void Update()
    {
        if (playerHealth != null)
            slider.value = playerHealth.currentHealth;
        else
            Debug.Log("playerHealth is NULL in HealthUI");
    }
}