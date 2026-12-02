using UnityEngine;
using TMPro;

public class TitleFlicker : MonoBehaviour
{
    private TextMeshProUGUI titleText;
    private float flickerTimer;
    public float flickerSpeed = 0.1f;

    void Start()
    {
        titleText = GetComponent<TextMeshProUGUI>();
    }

    void Update()
    {
        flickerTimer -= Time.deltaTime;
        if (flickerTimer <= 0f)
        {
            float alpha = Random.Range(0.7f, 1f);
            titleText.color = new Color(0.7f, 0f, 0f, alpha);
            flickerTimer = flickerSpeed;
        }
    }
}