
using System.Collections;
using System.Diagnostics.Metrics;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.UI;
using static UnityEngine.GraphicsBuffer;

public class JesterAI : MonoBehaviour
{
    public enum State
    {
        Idle,
        Wander,
        Investigate,
        Attack,
        Kill
    }

    [Header("State")]
    public State state = State.Idle;

    [Header("References")]
    public Transform player;
    private NavMeshAgent agent;
    public Animator animator;
    public LeverInteraction lever;
    public Image awarenessIndicator;

    [Header("Movement")]
    public float wanderSpeed = 1.5f;
    public float chaseSpeed = 3.5f;

    [Header("Wandering")]
    public float wanderRadius = 40f;

    [Header("Investigation")]
    public float playerDetectRadius = 3f;
    public float soundStoppingDistance = 5f;

    private Vector3 soundPosition;
    private SoundPriority currentSoundPriority = SoundPriority.Low;

    [Header("Spawning")]
    public float spawnDelay = 3f;
    private float spawnAt;
    private bool activated;

    [Header("Attacking / Kill")]
    public float attackRadius = 5f;
    public float attackTime = 3f;
    public float viewAngle = 120f;

    public LayerMask obstacleMask;

    private bool hasKilledPlayer;
    public float wanderAttackWait = 2f;
    public PlayerKillSequence playerKillSequence;



    [Header("Waiting")]
    public float minWanderIdleWait = 2f;
    public float maxWanderIdleWait = 6f;
    private bool isWaiting;

    private bool investigatingLever;
    private bool returnToLever;





    // these are for the hearing sound events from the sound system script
    private void OnEnable()
    {
        SoundSystem.OnSoundMade += HearSound;
    }

    private void OnDisable()
    {
        SoundSystem.OnSoundMade -= HearSound;
    }

    void Awake()
    {
        agent = GetComponent<NavMeshAgent>();

        agent.speed = wanderSpeed;
        agent.stoppingDistance = soundStoppingDistance;

        spawnAt = Time.time + spawnDelay;
        agent.isStopped = true;

        animator.SetBool("Idle", true);
    }

    void Update()
    {
        UpdateAwarenessIndicator();

        if (!activated)
        {
            if (Time.time >= spawnAt)
                Activate();

            return;
        }
        if (!hasKilledPlayer && player != null)
        {
            float distance = Vector3.Distance(
                player.position,
                transform.position
            );

            if (distance <= playerDetectRadius)
            {
                Debug.Log("PLAYER DETECTED! DISTANCE: " + distance);

                state = State.Kill;
            }
        }
        switch (state)
        {
            case State.Wander:
                DoWander();
                break;

            case State.Investigate:
                DoInvestigate();
                break;
            case State.Kill:
                KillPlayer();
                break;
            case State.Attack:
                DoAttack();
                break;
        }
    }

    public void Activate()
    {
        activated = true;
        state = State.Wander;
        animator.SetBool("Idle", false);

        agent.speed = wanderSpeed;
        agent.isStopped = false;

        PickWanderDestination();
    }

    // ------------ STATE BEHAVIOURS -------------------------------------------------------

    void DoWander()
    {
        agent.speed = wanderSpeed;

        agent.isStopped = false;

        if (agent.pathPending) return;

        // Check if the Jester has actually reached its destination
        if (agent.hasPath && agent.remainingDistance <= agent.stoppingDistance + 0.1f)
        {
            StartCoroutine(WaitAtWanderDestination());
        }
    }

    void DoInvestigate()
    {
        if (player != null)
        {
            float distanceToPlayer = Vector3.Distance(player.position, transform.position);

            if (distanceToPlayer <= playerDetectRadius)
            {
                state = State.Kill;
                return;
            }
        }

        if (isWaiting)
        {
            agent.isStopped = true;
            animator.SetBool("Investigate", false);
            return;
        }

        animator.SetBool("Attack", false);
        animator.SetBool("Kill", false);
        animator.SetBool("Idle", false);

        agent.speed = chaseSpeed;
        agent.isStopped = false;

        // Play running animation while moving
        if (agent.pathPending) return;

        if (agent.remainingDistance <= agent.stoppingDistance + 0.2f)
        {
            if (agent.velocity.sqrMagnitude > 0.1f) return;

            agent.isStopped = true;
            agent.ResetPath();

            animator.SetBool("Investigate", false);

            state = State.Attack;

            StartCoroutine(WaitAfterAttack());

            return;
        }

        animator.SetBool("Investigate", true);
    }

    void DoAttack()
    {
        agent.isStopped = true;
    }

    void KillPlayer()
    {
        if (hasKilledPlayer) return;

        if (player == null) return;

        hasKilledPlayer = true;

        agent.isStopped = true;
        agent.ResetPath();

        animator.SetTrigger("Kill");

        playerKillSequence.StartKillSequence();
    }



    // ----------- WANDER MOVEMENT -----------------------------------------------------

    void PickWanderDestination()
    {
        Vector3 randomPoint = transform.position + new Vector3(
            Random.Range(-wanderRadius, wanderRadius),
            0f,
            Random.Range(-wanderRadius, wanderRadius)
        );

        NavMeshHit hit;

        if (NavMesh.SamplePosition(
            randomPoint,
            out hit,
            wanderRadius,
            NavMesh.AllAreas))
        {
            agent.SetDestination(hit.position);
        }
    }


    // ----------- SOUND DETECTION ---------------------------------------------------------------

    private void HearSound(Vector3 position, float radius, SoundPriority priority)
    {
        if (!activated) return;

        if (hasKilledPlayer || state == State.Kill) return;

        float distance = Vector3.Distance(transform.position, position);

        if (distance > radius) return;

        if (state == State.Investigate && priority < currentSoundPriority)
            return;

        // Remember if we were investigating an active lever
        if (priority == SoundPriority.Distraction)
        {
            if (lever != null && lever.isOn)
            {
                returnToLever = true;
            }
        }

        soundPosition = position;
        currentSoundPriority = priority;

        // Only lever sounds should cause continuous attacking
        investigatingLever = (priority == SoundPriority.High);

        StopAllCoroutines();

        isWaiting = false;

        animator.SetBool("Attack", false);
        animator.SetBool("Idle", false);
        animator.SetBool("Investigate", true);

        state = State.Investigate;

        agent.speed = chaseSpeed;
        agent.stoppingDistance = soundStoppingDistance;

        agent.isStopped = false;
        agent.ResetPath();
        agent.SetDestination(soundPosition);
    }

    // --------- AWARENESS INDICATOR ------------------------------------------------------------------
    void UpdateAwarenessIndicator()
    {
        switch (state)
        {
            case State.Idle:
            case State.Wander:
                awarenessIndicator.color = Color.green;
                break;

            case State.Investigate:
                awarenessIndicator.color = Color.yellow;
                break;

            case State.Attack:
            case State.Kill:
                awarenessIndicator.color = Color.red;
                break;
        }
    }


    // --------- COROUTINES / WAITING -----------------------------------------------------------------

    IEnumerator WaitAtWanderDestination()
    {
        agent.isStopped = true;
        agent.ResetPath();

        animator.SetBool("Idle", true);

        float randomWait = Random.Range(minWanderIdleWait, maxWanderIdleWait);

        yield return new WaitForSeconds(randomWait);

        animator.SetBool("Idle", false);

        PickWanderDestination();

        agent.isStopped = false;
    }


    IEnumerator WaitAfterAttack()
    {
        isWaiting = true;

        agent.isStopped = true;
        agent.ResetPath();

        animator.SetBool("Investigate", false);
        animator.SetBool("Idle", false);
        animator.SetBool("Attack", true);

        // Only wait for lever OFF if this was a lever investigation
        if (investigatingLever)
        {
            while (lever != null && lever.isOn)
            {
                yield return null;
            }
        }

        // Wait for attack animation to finish
        yield return null;

        AnimatorStateInfo animInfo = animator.GetCurrentAnimatorStateInfo(0);

        while (animInfo.IsName("Attack") && animInfo.normalizedTime < 1f)
        {
            yield return null;
            animInfo = animator.GetCurrentAnimatorStateInfo(0);
        }

        animator.SetBool("Attack", false);
        animator.SetBool("Idle", true);

        float randomWait = Random.Range(minWanderIdleWait, maxWanderIdleWait);

        yield return new WaitForSeconds(randomWait);

        animator.SetBool("Idle", false);

        // Check if we should return to the lever
        if (returnToLever && lever != null && lever.isOn)
        {
            returnToLever = false;

            investigatingLever = true;
            currentSoundPriority = SoundPriority.High;

            state = State.Investigate;

            agent.speed = chaseSpeed;
            agent.stoppingDistance = soundStoppingDistance;

            agent.isStopped = false;
            agent.SetDestination(lever.transform.position);

            isWaiting = false;

            yield break;
        }

        // Otherwise, return to wandering
        returnToLever = false;
        investigatingLever = false;

        currentSoundPriority = SoundPriority.Low;

        state = State.Wander;

        agent.speed = wanderSpeed;
        agent.isStopped = false;

        PickWanderDestination();

        isWaiting = false;
    }



    /// <summary>
    ///  GIZMOS
    /// </summary>
    private void OnDrawGizmosSelected()
    {
        // Player detection radius
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, playerDetectRadius);

        // Wander radius
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, wanderRadius);

        // Attack radius
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(transform.position, attackRadius);

        // Calculate the left and right edges of the 120-degree cone
        Vector3 leftBoundary = Quaternion.Euler(0, -viewAngle / 2f, 0) * transform.forward;
        Vector3 rightBoundary = Quaternion.Euler(0, viewAngle / 2f, 0) * transform.forward;

        // Draw the cone lines
        Gizmos.color = Color.hotPink;
        Gizmos.DrawLine(transform.position, transform.position + leftBoundary * playerDetectRadius);
        Gizmos.DrawLine(transform.position, transform.position + rightBoundary * playerDetectRadius);

    }
}
