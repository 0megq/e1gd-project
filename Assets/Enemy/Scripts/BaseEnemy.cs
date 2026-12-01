using UnityEngine;
using UnityEngine.AI;

public class BaseEnemy : MonoBehaviour
{
    public enum EnemyState
    {
        Idle,
        Chasing,
        Attacking,
        Fleeing,
        Charging,
        Lunging,
        AttackOut,
        Jumping,
        Landing
    }

    protected float health = 0f;
    [SerializeField] protected float maxHealth = 100f;
    [SerializeField] protected float speed = 5f;
    [SerializeField] protected float damageAmount = 10f;

    [SerializeField] protected Transform target;

    protected NavMeshAgent agent = null;

    protected Renderer enemyRenderer;

    protected EnemyHealthBarController healthBarController;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    protected virtual void Start()
    {
        health = maxHealth;

        // Debug.Log(health);

        TryGetComponent<NavMeshAgent>(out agent);

        if (agent != null)
        {
            agent.speed = speed;
        }

        TryGetComponent<Renderer>(out enemyRenderer);

        TryGetComponent<EnemyHealthBarController>(out healthBarController);

        if (healthBarController != null)
        {
            healthBarController.SetHealth(health, maxHealth);
        }
    }

    protected void TrackPlayerTarget()
    {
        target = GameObject.FindGameObjectWithTag("Player").transform;
    }
    
    public virtual void ReceiveDamage(float damage)
    {
        if (health - damage <= 0)
        {
            Debug.Log(health);

            Destroy(gameObject);
        }

        health -= damage;

        if (healthBarController != null)
        {
            healthBarController.SetHealth(health, maxHealth);
        }
    }

    protected virtual void Attack()
    {
        // Debug.Log("Attack!");
    }
}
