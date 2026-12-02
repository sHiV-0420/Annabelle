using UnityEngine;

public class RainFollow : MonoBehaviour
{
    public Transform player;

    void Update()
    {
        if (player != null)
        {
            transform.position = new Vector3(
                player.position.x,
                transform.position.y,
                player.position.z
            );
        }
    }
}