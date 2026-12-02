using UnityEngine;

public class Jumpscare : MonoBehaviour
{
    public GameObject mutant;

    private bool triggered = false;
    private SkinnedMeshRenderer mesh;

    void Start()
    {
        // VERY IMPORTANT: get renderer from CHILD
        mesh = mutant.GetComponentInChildren<SkinnedMeshRenderer>();
        mesh.enabled = false;
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && !triggered)
        {
            triggered = true;

            Debug.Log("JUMPSCARE TRIGGERED");

            // SHOW MUTANT
            mesh.enabled = true;

            // PLACE IN FRONT OF PLAYER
            mutant.transform.position = other.transform.position + other.transform.forward * 2f;

            // FACE PLAYER
            mutant.transform.LookAt(other.transform);
        }
    }
}