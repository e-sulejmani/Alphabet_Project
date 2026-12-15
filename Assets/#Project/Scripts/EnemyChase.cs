using UnityEngine;

public class EnemyChase : MonoBehaviour
{
    public Transform player;

    public float detectionRange;
    public float loseRange;
    public float chaseSpeed;

    private EnemyPatrol patrolScript;
    private bool isChasing = false;

    void Start()
    {
        patrolScript = GetComponent<EnemyPatrol>();
    }

    void Update()
    {
        if (player == null)
            return;

        float distance = Vector3.Distance(
            transform.position,
            player.position
        );

        if (!isChasing && distance <= detectionRange)
        {
            isChasing = true;

            if (patrolScript != null)
                patrolScript.enabled = false;
        }


        if (isChasing && distance > loseRange)
        {
            isChasing = false;

            if (patrolScript != null)
                patrolScript.enabled = true;
        }


        if (isChasing)
        {
            Vector3 direction = player.position - transform.position;
            direction.y = 0;

            if (direction != Vector3.zero)
            {
                transform.rotation = Quaternion.Slerp(
                    transform.rotation,
                    Quaternion.LookRotation(direction),
                    5f * Time.deltaTime
                );
            }

            transform.position = Vector3.MoveTowards(
                transform.position,
                player.position,
                chaseSpeed * Time.deltaTime
            );
        }
    }
}