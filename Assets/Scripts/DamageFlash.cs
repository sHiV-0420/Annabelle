using UnityEngine;
using UnityEngine.UI;

public class DamageFlash : MonoBehaviour
{
    public Image flashImage;
    public float flashSpeed = 5f;

    void Update()
    {
        if (flashImage.color.a > 0)
        {
            Color c = flashImage.color;
            c.a -= Time.deltaTime * flashSpeed;
            flashImage.color = c;
        }
    }

    public void Flash()
    {
        flashImage.color = new Color(1, 0, 0, 0.5f);
    }
}