using UnityEngine;
using UnityEngine.AI;

public class Priest : MonoBehaviour
{
    public Transform player;
    NavMeshAgent agent;

    public float health = 300f;
    public float damage = 20f;
    public float attackDistance = 3f;

    float attackCooldown = 2f;
    float nextAttackTime = 0f;

    PlayerHide hide;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();

        if (player == null)
            player = GameObject.FindGameObjectWithTag("Player").transform;

        hide = player.GetComponent<PlayerHide>();
    }

    void Update()
    {
        if (player == null || agent == null) return;
        if (!agent.isOnNavMesh) return;

        // 🔥 HIDE SYSTEM
        if (hide != null && hide.IsHidden())
        {
            agent.isStopped = true;
            return;
        }
        else
        {
            agent.isStopped = false;
        }

        // Chase player
        agent.SetDestination(player.position);

        float dist = Vector3.Distance(transform.position, player.position);

        if (dist <= attackDistance && Time.time >= nextAttackTime)
        {
            Attack();
            nextAttackTime = Time.time + attackCooldown;
        }
    }

    void Attack()
    {
        Debug.Log("Priest Attacks!");

        PlayerHealth ph = player.GetComponent<PlayerHealth>();
        if (ph != null)
        {
            ph.TakeDamage((int)damage);
        }
    }

    public void TakeDamage(float dmg)
    {
        health -= dmg;

        Debug.Log("Priest Hit!");

        if (health <= 0)
        {
            Die();
        }
    }

    void Die()
    {
        Debug.Log("Boss Defeated!");
        Destroy(gameObject);

        // Optional win condition
        Time.timeScale = 0f;
    }
}