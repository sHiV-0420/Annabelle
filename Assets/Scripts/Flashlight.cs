using UnityEngine;

public class Flashlight : MonoBehaviour
{
    public Light lightSource;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.F))
        {
            lightSource.enabled = !lightSource.enabled;
        }
    }
}