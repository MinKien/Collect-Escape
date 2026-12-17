using UnityEngine;

// Ghost: patrols between waypoints, chases the player when it sees or hears them.
// Uses a CharacterController and line-of-sight raycasts (no NavMesh needed).
// For the maze level see MazeGhost.
[RequireComponent(typeof(CharacterController))]
public class EnemyAI : MonoBehaviour
{
    public Transform[] waypoints;
    public Transform player;

    [Header("Speed")]
    public float patrolSpeed = 1.8f;
    public float chaseSpeed = 4f;

    [Header("Senses")]
    public float viewDistance = 11f;
    public float viewAngle = 130f;
    public float hearDistance = 2.5f;
    public float catchDistance = 1.2f;
    public float eyeHeight = 1.5f;

    [Header("Behaviour")]
    public float waitAtWaypoint = 1.2f;
    public float searchTime = 3f;
    public float giveUpTime = 4f;

    enum State { Patrol, Chase, Search }
    State state = State.Patrol;

    CharacterController controller;
    int waypointIndex;
    Vector3 lastKnownPosition;
    float waitTimer;
    float searchTimer;
    float lostTimer;

    public string CurrentState { get { return state.ToString(); } }

    void Awake()
    {
        controller = GetComponent<CharacterController>();
    }

    void Update()
    {
        if (GameManager.Instance != null && (!GameManager.Instance.IsPlaying || !GameManager.Instance.GraceOver)) return;
        if (player == null || waypoints == null || waypoints.Length == 0) return;

        bool sees = CanSeePlayer();
        if (sees)
        {
            lastKnownPosition = player.position;
            state = State.Chase;
            lostTimer = 0f;

            if (FlatDistance(transform.position, player.position) <= catchDistance)
            {
                if (GameManager.Instance != null) GameManager.Instance.PlayerCaught();
                return;
            }
        }

        switch (state)
        {
            case State.Chase:
                MoveTowards(lastKnownPosition, chaseSpeed);
                if (!sees)
                {
                    lostTimer += Time.deltaTime;
                    if (FlatDistance(transform.position, lastKnownPosition) < 0.6f || lostTimer > giveUpTime)
                    {
                        state = State.Search;
                        searchTimer = searchTime;
                    }
                }
                break;

            case State.Search:
                searchTimer -= Time.deltaTime;
                transform.Rotate(0f, 70f * Time.deltaTime, 0f);
                if (searchTimer <= 0f)
                {
                    waypointIndex = NearestWaypoint();
                    waitTimer = 0f;
                    state = State.Patrol;
                }
                break;

            default:
                Patrol();
                break;
        }
    }

    void Patrol()
    {
        if (waitTimer > 0f)
        {
            waitTimer -= Time.deltaTime;
            return;
        }

        Vector3 target = waypoints[waypointIndex].position;
        if (FlatDistance(transform.position, target) < 0.5f)
        {
            waypointIndex = (waypointIndex + 1) % waypoints.Length;
            waitTimer = waitAtWaypoint;
            return;
        }
        MoveTowards(target, patrolSpeed);
    }

    bool CanSeePlayer()
    {
        Vector3 eye = transform.position + Vector3.up * eyeHeight;
        Vector3 target = player.position + Vector3.up * 1.2f;
        Vector3 toTarget = target - eye;
        float distance = toTarget.magnitude;

        float maxDistance = state == State.Chase ? viewDistance * 1.3f : viewDistance;
        if (distance > maxDistance) return false;

        bool heard = distance <= hearDistance;
        bool inCone = Vector3.Angle(transform.forward, Vector3.ProjectOnPlane(toTarget, Vector3.up)) <= viewAngle * 0.5f;
        if (!heard && !inCone && state != State.Chase) return false;

        RaycastHit hit;
        if (Physics.Raycast(eye, toTarget.normalized, out hit, distance, ~0, QueryTriggerInteraction.Ignore))
            return hit.transform.root == player.root;
        return true;
    }

    void MoveTowards(Vector3 target, float speed)
    {
        Vector3 dir = target - transform.position;
        dir.y = 0f;
        if (dir.sqrMagnitude < 0.0001f) return;
        dir.Normalize();

        transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(dir), 8f * Time.deltaTime);
        controller.Move(dir * speed * Time.deltaTime + Vector3.down * 2f * Time.deltaTime);
    }

    int NearestWaypoint()
    {
        int best = 0;
        float bestDist = float.MaxValue;
        for (int i = 0; i < waypoints.Length; i++)
        {
            float d = FlatDistance(transform.position, waypoints[i].position);
            if (d < bestDist) { bestDist = d; best = i; }
        }
        return best;
    }

    static float FlatDistance(Vector3 a, Vector3 b)
    {
        a.y = 0f; b.y = 0f;
        return Vector3.Distance(a, b);
    }
}
