using UnityEngine;

public class PlayerHide : MonoBehaviour
{
    private bool isHidden = false;
    private Renderer[] allRenderers;

    void Start()
    {
        allRenderers = GetComponentsInChildren<Renderer>();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.E))
        {
            isHidden = !isHidden;

            foreach (Renderer r in allRenderers)
                r.enabled = !isHidden;

            Debug.Log("isHidden = " + isHidden);
        }
    }

    public bool IsHidden()
    {
        return isHidden;
    }
}