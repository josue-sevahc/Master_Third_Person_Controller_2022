using UnityEngine;
using UnityEngine.AI;
using MasterController.FSM.PlayerFSM;

public class Enemy : MonoBehaviour
{
    public float viewRadius = 10f;
    public float viewAngle = 110f;

    public GameObject player;
    private NavMeshAgent agent;
    private Rigidbody rb;
    private Vector3 randomDestination;
    private float reloadTime = 10f;
    private float currentTime;

    public float attackRange = 2.0f;
    public int attackDamage = 10;
    bool damageble = true;

    [SerializeField] private GameObject storedPlayer;
    [SerializeField] private float memoryTime = 10f;
    [SerializeField] private float currentMemoryTime;
    //----------------------------------
    public Animator anim;
    public CapsuleCollider collider;
    public NavMeshAgent navMesh;
    private AudioSource _audioSource;
    public AudioClip damageShotSFX;
    public float countDeathFrame = 10f;
    public int countDamageFrame = 5;
    public float damageAnimTime = 1.5f;

    public GameObject weaponParent;
    private GameObject weapon;
    public float weaponAttackRange = 10.0f;
    public int weapomDamage = 10;
    public float fireRate = 1f;
    private float nextFireTime;
    private Transform firePoint;

    public Animator animator;
    private Animation weaponAnimation;

    private bool IsDeath = false;
    [SerializeField] private int maxHealth = 100; // Sa?de m?xima
    [SerializeField] public int CurrentHealth;

    protected void SetHealth(int maxHealth)
    {
        CurrentHealth = maxHealth;
    }

    private void Start()
    {
        collider = this.GetComponent<CapsuleCollider>();
        agent = this.GetComponent<NavMeshAgent>();
        rb = this.GetComponent<Rigidbody>();
        anim = this.GetComponent<Animator>();
        _audioSource = this.GetComponent<AudioSource>();
        currentTime = 0;
        SetHealth(maxHealth);

        weapon = weaponParent.transform.GetChild(0).gameObject;
        firePoint = weapon.transform.GetChild(0).transform;
        weaponAnimation = weapon.GetComponent<Animation>();
        weapon.SetActive(false);
    }

    private void Update()
    {
        UpdateAnimator();

        if (IsDeath)
        {
            collider.enabled = false;
            agent.velocity = Vector3.zero;
            agent.SetDestination(Vector3.zero);
            countDeathFrame -= 1f * Time.deltaTime;
            if (countDeathFrame <= 0f)
            {
                Die();
            }
        }
        else
        {
            // Check if Player is in view
            if (player == null)
            {
                player = PlayerInView();
            }
            if (player != null && !IsDeath)
            {
                storedPlayer = player;
                currentMemoryTime = memoryTime;
                agent.SetDestination(player.transform.position);
                agent.speed = 3;
                Attack(player);
            }
            else if (storedPlayer != null && currentMemoryTime > 0 && !IsDeath)
            {
                currentMemoryTime -= Time.deltaTime;
                agent.SetDestination(storedPlayer.transform.position);
                agent.speed = 3;
                Attack(storedPlayer);
            }
            else
            {
                // Check reload time
                agent.speed = Random.Range(1, 2);
                if (viewRadius > 30)
                    viewRadius -= Time.deltaTime;
                currentTime -= Time.deltaTime;
                if (currentTime <= 0)
                {
                    // Set a new random destination
                    randomDestination = RandomNavSphere(transform.position, viewRadius, -1);
                    agent.SetDestination(randomDestination);

                    // Reset reload time
                    currentTime = reloadTime;
                }
            }
        }
        
        /*
        // Verificar se o jogador está dentro do alcance da arma
        if (IsPlayerInRange())
        {
            // Ativar o objeto da arma
            weapon.SetActive(true);

            // Mire na direção do jogador
            transform.LookAt(GetPlayerPosition());

            // Iniciar a animação de ataque
            //weaponAnimation.Play("Shoot");

            // Atirar no jogador
            Shoot();
        */
    }

    void WeapomAttack()
    {
        weapon.SetActive(true);
        animator.SetTrigger("HoldWeapon");

        if (IsPlayerInRange())
        {
            animator.SetTrigger("Aim");

            Vector3 direction = player.transform.position - transform.position;
            Quaternion lookRotation = Quaternion.LookRotation(direction);
            transform.rotation = Quaternion.Slerp(transform.rotation, lookRotation, Time.deltaTime * 5f);

            if (IsPlayerInRange())
            {
                animator.SetTrigger("Shoot");
                Shoot();
            }
            else
            {
                animator.SetTrigger("Idle");
            }
        }
    }

    private bool IsPlayerInRange()
    {
        Vector3 playerPosition = GetPlayerPosition();
        float distance = Vector3.Distance(transform.position, playerPosition);
        return distance <= attackRange;
    }

    private Vector3 GetPlayerPosition()
    {
        return GameObject.FindWithTag("Player").transform.position;
    }

    private void Shoot()
    {
        weapon.GetComponent<Weapon>().Shoot();
    }

    public void Attack(GameObject target)
    {
        if (target.CompareTag("Player") && Vector3.Distance(transform.position, target.transform.position) <= attackRange)
        {
            Collider[] colliders = Physics.OverlapSphere(target.transform.position, target.GetComponent<CapsuleCollider>().radius);
            foreach (Collider collider in colliders)
            {
                if (collider.gameObject == target)
                {
                    anim.SetBool("isAttacking", true);
                    target.GetComponent<PlayerStatus>().TakeDamage(attackDamage);
                    break;
                }
            }
        }
        else
        {
            anim.SetBool("isAttacking", false);
        }
    }

    private void UpdateAnimator()
    {
        anim.SetFloat("Speed", agent.velocity.magnitude);
    }

    private void OnAnimatorMove()
    {
        if (anim.GetBool("isAttacking"))
        {
            agent.velocity = Vector3.zero;
        }
    }


    private GameObject PlayerInView()
    {
        Collider[] hitColliders = Physics.OverlapSphere(transform.position, viewRadius);
        foreach (Collider collider in hitColliders)
        {
            if (collider.CompareTag("Player"))
            {
                GameObject player = collider.gameObject;
                Vector3 direction = (player.transform.position - transform.position).normalized;
                float angle = Vector3.Angle(direction, transform.forward);
                if (angle < viewAngle * 0.5f)
                {
                    return player; 
                }
            }
        }

        return null;
    }

    public static Vector3 RandomNavSphere(Vector3 origin, float distance, int layerMask)
    {
        Vector3 randomDirection = Random.insideUnitSphere * distance;
        randomDirection += origin;
        NavMeshHit navHit;
        NavMesh.SamplePosition(randomDirection, out navHit, distance, layerMask);
        return navHit.position;
    }

    public void TakeDamage(int damage)
    {
        damageAnimTime = 5.0f;
        damageble = false;
        CurrentHealth -= damage;
        _audioSource.PlayOneShot(damageShotSFX, 0.8f);
        AnimDamage();
        if (damage >= 10)
        {
            anim.SetTrigger("HighDamage");
        }
        if (CurrentHealth <= 0)
        {
            IsDeath = true;
            anim.SetBool("isDeath", IsDeath);
        }
    }

    private void AnimDamage()
    {
        agent.SetDestination(this.transform.position);
        for (int f = countDamageFrame; f > 0f; f--)
        {
            agent.velocity = Vector3.zero;
            Debug.Log("agent velocity " + countDamageFrame);
            if (f <= 0f)
            {
                agent.SetDestination(player.transform.position);
            }
        }
        /*
        if (damageAnimTime <= 0)
        {
            SetAnimationDamage();
        }*/
    }

    public void SetAnimationDamage()
    {
        // Set a new random destination
        agent.SetDestination(this.transform.position);
        anim.SetTrigger("isDamaged");
        damageble = true;

        PlayerInView();

        // Reset reload time
        damageAnimTime = 1.3f;
    }

    public void Die()
    {
        Destroy(gameObject);
    }
}
