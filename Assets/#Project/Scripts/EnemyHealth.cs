using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    public int health;

    public void TakeDamage(int damage)
    {
        health -= damage;

        Debug.Log("Enemy health : " + health);

        if (health <= 0)
        {
            Die();
        }
    }

    void Die()
    {
        Debug.Log("The enemy has been defeated whoop whoop!!");

        Destroy(gameObject);
    }
}
