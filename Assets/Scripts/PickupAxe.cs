using UnityEngine;

public class PickupAxe : MonoBehaviour
{
    public GameObject axeInHand;

    void Start()
    {
        axeInHand.SetActive(false); // hide axe in hand
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log("Picked Axe"); // 👈 check console

            axeInHand.SetActive(true);
            Destroy(gameObject);
        }
    }
}
