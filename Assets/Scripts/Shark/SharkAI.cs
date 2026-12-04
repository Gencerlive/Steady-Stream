using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SharkAI : MonoBehaviour
{
    [Header("Components")]
    private List<GameObject> currentlyInWater = new List<GameObject>();
    [SerializeField] private Rigidbody rigidbody;
    [SerializeField] private Animator animator;

    [Header("Objects")]
    private Transform playerTransform;

    public LayerMask scanningMask;

    [HideInInspector] public Transform startingPoint;
    [HideInInspector] public Transform endPoint;

    [Header("Variables")]
    //Detection Variables
    [SerializeField] private int waterLayer = 4;
    public float detectionRange;

    public float endPointForgivness;

    //Speed Variables
    public float searchSpeed;
    public float chaseSpeed;

    //Chase timer variables
    public float chaseTime;
    private float chaseTimer;

    public float breakTime;

    private bool chasingPlayer;

    private bool stoppingChase;

    private void Awake()
    {
        playerTransform = GameObject.FindAnyObjectByType<PlayerMovement>().transform;
    }
    
    private void Update()
    {
        HandleAnims();
        HandleTimers();

        if(!stoppingChase)
            SearchForPlayer();

        if (chasingPlayer)
            ChasePlayer();
        else
            BaseMovement();
    }

    private void ChasePlayer()
    {
        Vector3 direction = (playerTransform.position - transform.position).normalized;

        rigidbody.linearVelocity = chaseSpeed * direction;

        transform.LookAt(playerTransform.position);
    }

    private void BaseMovement()
    {
        Vector3 direction = (endPoint.position - transform.position).normalized;

        rigidbody.linearVelocity = searchSpeed * direction;

        //Set the new Rotation
        transform.LookAt(endPoint.position);

        if (Vector3.Distance(transform.position, endPoint.position) < endPointForgivness)
            ReachedEndPoint();
    }

    private void SearchForPlayer()
    {
        Vector3 direction = (playerTransform.position - transform.position).normalized;

        if (Physics.Raycast(transform.position, direction, out RaycastHit hit, detectionRange, scanningMask)) {
            //Check if we hit the player
            if (hit.transform == playerTransform)
            {
                if (!chasingPlayer)
                {
                    chasingPlayer = true;

                    chaseTimer = chaseTime;
                }
            }
        }
    }

    private void HandleTimers()
    {
        if (chasingPlayer)
        {
            if (chaseTimer > 0)
                chaseTimer -= Time.deltaTime;
            else if (chasingPlayer)
                StartCoroutine(StopChasingPlayer());
        }
    }

    private IEnumerator StopChasingPlayer()
    {
        stoppingChase = true;

        chasingPlayer = false;

        chaseTimer = 0;

        yield return new WaitForSeconds(breakTime);

        stoppingChase = false;
    }

    private void HandleAnims()
    {
        animator.SetBool("IsChasing", chasingPlayer);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.layer == waterLayer)
        {
            currentlyInWater.Add(other.gameObject);

            rigidbody.useGravity = false;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        currentlyInWater.Remove(other.gameObject);

        if (other.gameObject.layer == waterLayer && currentlyInWater.Count == 0)
        {
            OutOfWater();
        }
    }

    private void OutOfWater()
    {
        rigidbody.useGravity = true;
    }

    private void ReachedEndPoint()
    {
        stoppingChase = true;

        Destroy(gameObject);
    }

    public void DisableChase()
    {
        chasingPlayer = false;
        stoppingChase = true;

        StopAllCoroutines();
    }
}