using UnityEngine;

public class PlayerAttack : MonoBehaviour
{
    [Header("Attack Settings")]
    public GameObject projectilePrefab;
    public Transform attackPoint;

    public float attackCooldown;
    public float attackRange;

    private float nextAttackTime;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.O))
        {
            if (Time.time >= nextAttackTime)
            {
                Attack();
            }
        }
    }

    void Attack()
    {
        if (projectilePrefab == null || attackPoint == null)
            return;

        Transform closestEnemy = FindClosestEnemy();

        GameObject projectile = Instantiate(
            projectilePrefab,
            attackPoint.position,
            attackPoint.rotation
        );

        PlayerProjectile projectileScript =
            projectile.GetComponent<PlayerProjectile>();

        if (projectileScript == null)
        {
            Destroy(projectile);
            return;
        }

        if (closestEnemy != null)
        {
            projectileScript.SetTarget(closestEnemy);
        }
        else
        {
            projectileScript.SetDirection(attackPoint.forward);
        }

        nextAttackTime = Time.time + attackCooldown;
    }

    Transform FindClosestEnemy()
    {
        GameObject[] enemies =
            GameObject.FindGameObjectsWithTag("Enemy");

        Transform closestEnemy = null;

        float closestDistance = attackRange;

        foreach (GameObject enemy in enemies)
        {
            EnemyHealth health = enemy.GetComponent<EnemyHealth>();

            if (health == null || health.health <= 0)
                continue;

            float distance = Vector3.Distance(
                transform.position,
                enemy.transform.position
            );

            if (distance <= closestDistance)
            {
                closestDistance = distance;
                closestEnemy = enemy.transform;
            }
        }

        return closestEnemy;
    }
}