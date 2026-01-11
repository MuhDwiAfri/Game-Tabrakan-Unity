using UnityEngine;
using UnityEngine.AI;

public class BocilWalk : MonoBehaviour
{
    public Transform player;          // Drag objek Player ke sini
    public float detectionRange = 5f; // Jarak interaksi
    public float patrolRadius = 8f;   // Radius jalan-jalan santai
    private NavMeshAgent agent;
    private float timer;
    public float wanderTimer = 5f;

    // public GameObject dialogueBox;    // Slot UI TextBox
    // public Dialogue dialogueScript;   // Slot script Dialogue

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        if (agent != null) {
            agent.stoppingDistance = 2.5f;
        }
        timer = wanderTimer;
    }

    void Update()
    {
        if (player == null) return;

        float distanceToPlayer = Vector3.Distance(transform.position, player.position);
        
        if (distanceToPlayer < detectionRange) {
            ChasePlayer();
        } else {
            Wander();
        }
    }

    void ChasePlayer()
    {
        agent.SetDestination(player.position);
        agent.speed = 5f;
    }

    void Wander()
    {
        timer += Time.deltaTime;
        if (timer >= wanderTimer)
        {
            Vector3 newPos = RandomNavSphere(transform.position, patrolRadius, -1);
            agent.SetDestination(newPos);
            agent.speed = 2f;
            timer = 0;
        }
    }

    public static Vector3 RandomNavSphere(Vector3 origin, float dist, int layermask)
    {
        Vector3 randDirection = Random.insideUnitSphere * dist;
        randDirection += origin;
        NavMeshHit navHit;
        NavMesh.SamplePosition(randDirection, out navHit, dist, layermask);
        return navHit.position;
    }

    // // Perbaikan: Fungsi ini harus di luar Update() dan menggunakan string "Player"
    // private void OnTriggerStay(Collider other)
    // {
    //     if (other.CompareTag("Player") && Input.GetKeyDown(KeyCode.Space))
    //     {
    //         if (dialogueBox != null && dialogueScript != null)
    //         {
    //             dialogueBox.SetActive(true);
    //             dialogueScript.StartDialogue();
    //         }
    //     }
    // }
}