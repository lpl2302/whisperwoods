using UnityEngine;
using UnityEngine.AI;
public class NPCMove : MonoBehaviour
{
    public Transform[] waypoints;
    private NavMeshAgent agent;
    private Animator animator;
    private int current = 0;
    private bool isInteracting = false;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        animator = GetComponentInChildren<Animator>();
        agent.SetDestination(waypoints[0].position);
    }

    void Update()
    {
        if (isInteracting) return;

        if (agent.remainingDistance < 0.5f)
        {
            current = (current + 1) % waypoints.Length;
            agent.SetDestination(waypoints[current].position);
        }

        animator.SetBool("Walk", agent.velocity.magnitude > 0.1f);
    }

    public void StopMoving()
    {
        isInteracting = true;
        agent.ResetPath();
        animator.SetBool("Walk", false);
    }

    public void ResumeMoving()
    {
        isInteracting = false;
        agent.SetDestination(waypoints[current].position);
    }
}