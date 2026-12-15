using UnityEngine;

public class PlayerProjectile : MonoBehaviour
{
    public float speed;
    public int damage;
    public float maxLifetime;

    private Transform target;
    private Vector3 direction;

    private bool hasTarget = false;

    void Start()
    {
        Destroy(gameObject, maxLifetime);
    }

    public void SetTarget(Transform enemy)
    {
        target = enemy;
        hasTarget = true;
    }

    public void SetDirection(Vector3 shootDirection)
    {
        direction = shootDirection.normalized;
        hasTarget = false;
    }

    void Update()
    {
        if (hasTarget)
        {
            if (target == null)
            {
                hasTarget = false;
                direction = transform.forward;
            }
            else
            {
                direction = (target.position - transform.position).normalized;
            }
        }

        transform.position += direction * speed * Time.deltaTime;

        if (direction != Vector3.zero)
        {
            transform.rotation = Quaternion.LookRotation(direction);
        }

        if (hasTarget && target != null)
        {
            if (Vector3.Distance(transform.position, target.position) < 0.2f)
            {
                HitEnemy();
            }
        }
    }

    void HitEnemy()
    {
        if (target != null)
        {
            EnemyHealth enemyHealth =
                target.GetComponent<EnemyHealth>();

            if (enemyHealth != null)
            {
                enemyHealth.TakeDamage(damage);
            }
        }

        Destroy(gameObject);
    }
}