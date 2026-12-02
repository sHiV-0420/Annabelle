using UnityEngine;
using UnityEngine.AI;

public class Mutant : MonoBehaviour
{
    public Transform player;
    public float speed = 4f;
    public float attackRange = 2f;
    public float attackDamage = 10f;
    public float attackCooldown = 1.5f;

    private NavMeshAgent agent;
    private float attackTimer = 0f;
    private PlayerHealth playerHealth;
    private PlayerHide playerHide;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        playerHealth = player.GetComponent<PlayerHealth>();
        playerHide = player.GetComponent<PlayerHide>();
        Debug.Log(gameObject.name + " on NavMesh: " + agent.isOnNavMesh);
    }

    void Update()
    {
        if (!agent.isOnNavMesh) return;

        bool hidden = playerHide != null && playerHide.IsHidden();
        float distance = Vector3.Distance(transform.position, player.position);

        if (!hidden && distance <= 15f)
        {
            // Chase
            agent.isStopped = false;
            agent.SetDestination(player.position);

            // Attack
            if (distance <= attackRange)
            {
                attackTimer -= Time.deltaTime;

                if (attackTimer <= 0f)
                {
                    DealDamage();
                    attackTimer = attackCooldown;
                }
            }
        }
        else if (hidden)
        {
            agent.isStopped = true; // or use search logic
        }
    }

    void DealDamage()
    {
        if (playerHealth != null)
        {
            playerHealth.TakeDamage(attackDamage);
            Debug.Log("Mutant attacked player for " + attackDamage);
        }
    }
}