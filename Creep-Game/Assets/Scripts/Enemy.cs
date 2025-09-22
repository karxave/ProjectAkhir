using UnityEngine;
using UnityEngine.AI;
using System.Collections;

public class Enemy : MonoBehaviour
{
    [Header("Patrol Settings")]
    [SerializeField] public Transform[] patrolPoints;
    [SerializeField] public float stoppingDistance = 0.5f;

    [Header("Chase Settings")]
    [SerializeField] public Transform player;
    [SerializeField] public float chaseDistance = 5f;
    [SerializeField] private AudioSource _audioSource;
    [SerializeField] private AudioClip _audioClip;

    [HideInInspector] public NavMeshAgent agent;

    private BaseState currentState;

    // States
    public PatrolState patrolState = new PatrolState();
    public ChaseState chaseState = new ChaseState();
   
    public RetreatState retreatState = new RetreatState();

    // Power state flag
    [HideInInspector] public bool isPowered = false;
    public Animator animator;
    

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();

        animator = GetComponent<Animator>();
    }

    private void Start()
    {
       
        SwitchState(patrolState); // Start patrolling

    }

    private void Update()
    {

        currentState?.UpdateState(this);

        animator.SetFloat("Velocity", agent.velocity.magnitude);
    }

    public void SwitchState(BaseState newState)
    {
        currentState?.ExitState(this);
        currentState = newState;
        currentState?.EnterState(this);
    }


    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            if (isPowered)
            {
                // Enemy dies when player has power
                _audioSource.PlayOneShot(_audioClip);
                Destroy(gameObject);
            }
            else
            {
                // Player dies when no power
                Player playerScript = collision.gameObject.GetComponent<Player>();
                if (playerScript != null)
                {
                    player.GetComponent<Player>().PlayerIsDead(); // Call player death logic
                }
            }
        }
    }

    

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (isPowered)
            {
                Destroy(gameObject);
            }
            else
            {
                SwitchState(patrolState);
            }
        }
    }

    // Called by PowerCoin script
    public void ActivateRetreat(float duration)
    {
        if (!isPowered)
            StartCoroutine(RetreatRoutine(duration));
    }

    private IEnumerator RetreatRoutine(float duration)
    {
        isPowered = true;
        SwitchState(retreatState);

        yield return new WaitForSeconds(duration);

        isPowered = false;

        // Return to chase or patrol
        float distanceToPlayer = Vector3.Distance(transform.position, player.position);
        if (distanceToPlayer <= chaseDistance)
            SwitchState(chaseState);
        else
            SwitchState(patrolState);
    }
}




