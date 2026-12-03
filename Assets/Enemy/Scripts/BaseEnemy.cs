using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Audio;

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
    [SerializeField] protected AudioClip hitSound;
    [SerializeField] AudioMixerGroup sfxGroup;
    [SerializeField] protected AudioClip deathSound;

    GameObject healthDrop;

    protected NavMeshAgent agent = null;

    protected Renderer enemyRenderer;

    protected EnemyHealthBarController healthBarController;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    protected virtual void Start()
    {
        health = maxHealth;

        healthDrop = Resources.Load<GameObject>("HealthDrop/HealthDrop");
        Debug.Log(healthDrop);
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
            if (deathSound != null) PlaySound(deathSound);
            
            if(Random.value <= healthDrop.GetComponent<HealthDropScript>().dropChance)
            {
                Vector3 pos = new Vector3(transform.position.x, -0.5f, transform.position.z);
                Instantiate(healthDrop, pos, Quaternion.identity);
            }
            
            Destroy(gameObject);
        }
        else if (hitSound != null)
        {
            PlaySound(hitSound);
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

    void PlaySound(AudioClip clip)
    {
        if (clip == null) return;
        GameObject go = new GameObject("TempSFX");
        go.transform.position = transform.position;
        AudioSource src = go.AddComponent<AudioSource>();
        src.clip = clip;
        src.outputAudioMixerGroup = sfxGroup;
        src.spatialBlend = 1f;
        src.Play();
        Destroy(go, clip.length);
    }
}
