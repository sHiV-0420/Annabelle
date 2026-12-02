using UnityEngine;

public class Gun : MonoBehaviour
{
    public float range = 50f;
    public int damage = 30;

    void Update()
    {
        if (!PlayerMode.instance.canShoot) return;

        if (Input.GetMouseButtonDown(0))
        {
            Ray ray = new Ray(transform.position, transform.forward);
            RaycastHit hit;

            if (Physics.Raycast(ray, out hit, range))
            {
                if (hit.collider.CompareTag("Enemy"))
                {
                    hit.collider.GetComponent<EnemyHealth>().TakeDamage(damage);
                }
            }
        }
    }
}