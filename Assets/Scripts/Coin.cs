using UnityEngine;

public class Coin : MonoBehaviour
{
    public float rotateSpeed = 90f;
    private bool collected = false;    // ADD THIS

    void Update()
    {
        transform.Rotate(Vector3.up * rotateSpeed * Time.deltaTime);
    }

    void OnTriggerEnter(Collider other)
    {
        if (collected) return;         // ADD THIS — stop double counting

        if (other.CompareTag("Player"))
        {
            collected = true;          // ADD THIS

            if (GameManager.instance != null)
                GameManager.instance.CoinCollected();

            CoinUI coinUI = FindObjectOfType<CoinUI>();
            if (coinUI != null)
                coinUI.UpdateCoin();

            Destroy(gameObject);
        }
    }
}