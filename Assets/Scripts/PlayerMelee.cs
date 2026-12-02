using UnityEngine;
using System.Collections;

public class PlayerMelee : MonoBehaviour
{
    public float damage = 30f;
    public float range = 3f;
    public float attackCooldown = 1f;

    public Camera playerCamera;
    public Transform weapon;

    public GameObject hitEffect;
    public GameObject bloodEffect;

    private bool isAttacking = false;

    void Update()
    {
        if (Input.GetMouseButtonDown(0) && !isAttacking)
        {
            StartCoroutine(Swing());
        }
    }

    IEnumerator Swing()
    {
        isAttacking = true;

        Quaternion startRot = weapon.localRotation;
        Quaternion endRot = startRot * Quaternion.Euler(-120f, 0f, 0f);

        float t = 0;

        // 🪓 Swing forward
        while (t < 1)
        {
            t += Time.deltaTime * 10f;
            weapon.localRotation = Quaternion.Lerp(startRot, endRot, t);
            yield return null;
        }

        // 💥 HIT DETECTION (at swing peak)
        RaycastHit hit;
        if (Physics.Raycast(playerCamera.transform.position, playerCamera.transform.forward, out hit, range))
        {
            EnemyAI enemy = hit.transform.GetComponent<EnemyAI>();

            if (enemy != null)
            {
                enemy.TakeDamage(damage);

                if (bloodEffect != null)
                    Instantiate(bloodEffect, hit.point, Quaternion.LookRotation(hit.normal));
            }
            else
            {
                if (hitEffect != null)
                    Instantiate(hitEffect, hit.point, Quaternion.LookRotation(hit.normal));
            }
        }

        yield return new WaitForSeconds(0.1f);

        // 🪓 Return back
        t = 0;
        while (t < 1)
        {
            t += Time.deltaTime * 10f;
            weapon.localRotation = Quaternion.Lerp(endRot, startRot, t);
            yield return null;
        }

        yield return new WaitForSeconds(attackCooldown);
        isAttacking = false;
    }
}