using UnityEngine;

public class EnemyAttack : MonoBehaviour
{
    public Transform player;

    public float attackRange;
    public float attackCooldown;

    private float nextAttackTime;

    void Update()
    {
        if (player == null)
            return;

        float distance = Vector3.Distance(transform.position, player.position);

        if (distance <= attackRange)
        {
            if (Time.time >= nextAttackTime)
            {
                AttackPlayer();

                nextAttackTime = Time.time + attackCooldown;
            }
        }
    }

    void AttackPlayer()
    {
        PlayerHealth health = player.GetComponent<PlayerHealth>();

        if (health != null)
        {
            health.LoseHeart();
        }
    }
}