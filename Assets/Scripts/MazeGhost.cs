using System.Collections.Generic;
using UnityEngine;

// Ghost for the maze level: wanders the maze using BFS path finding, chases when it sees/hears the player,
// and follows the maze corridors to where it last saw them.
[RequireComponent(typeof(CharacterController))]
public class MazeGhost : MonoBehaviour
{
    public MazeGrid maze;
    public Transform player;

    [Header("Speed")]
    public float patrolSpeed = 2.2f;
    public float chaseSpeed = 4.3f;

    [Header("Senses")]
    public float viewDistance = 14f;
    public float viewAngle = 140f;
    public float hearDistance = 3f;
    public float catchDistance = 1.2f;
    public float eyeHeight = 1.5f;

    [Header("Behaviour")]
    public float searchTime = 3f;
    public float giveUpTime = 6f;
    public int minPatrolDistance = 5;

    enum State { Patrol, Chase, Search }
    State state = State.Patrol;

    CharacterController controller;
    readonly List<Vector2Int> path = new List<Vector2Int>();
    int pathIndex;
    float repathTimer, waitTimer, searchTimer, lostTimer;
    Vector3 lastKnown;

    public string CurrentState { get { return state.ToString(); } }

    void Awake()
    {
        controller = GetComponent<CharacterController>();
    }

    void Update()
    {
        GameManager gm = GameManager.Instance;
        if (gm != null && (!gm.IsPlaying || !gm.GraceOver)) return;
        if (maze == null || player == null) return;

        bool sees = CanSeePlayer();
        if (sees)
        {
            lastKnown = player.position;
            state = State.Chase;
            lostTimer = 0f;
            if (Flat(transform.position, player.position) <= catchDistance)
            {
                if (gm != null) gm.PlayerCaught();
                return;
            }
        }

        switch (state)
        {
            case State.Chase:
                if (sees)
                {
                    MoveTo(player.position, chaseSpeed);
                    path.Clear();
                    pathIndex = 0;
                    repathTimer = 0f;
                }
                else
                {
                    lostTimer += Time.deltaTime;
                    repathTimer -= Time.deltaTime;
                    if (repathTimer <= 0f)
                    {
                        PlanPath(maze.WorldToCell(lastKnown));
                        repathTimer = 0.5f;
                    }

                    bool arrived;
                    if (pathIndex < path.Count)
                    {
                        StepAlongPath(chaseSpeed);
                        arrived = false;
                    }
                    else
                    {
                        MoveTo(lastKnown, chaseSpeed);
                        arrived = Flat(transform.position, lastKnown) < 0.8f;
                    }

                    if (arrived || lostTimer > giveUpTime)
                    {
                        state = State.Search;
                        searchTimer = searchTime;
                        path.Clear();
                        pathIndex = 0;
                    }
                }
                break;

            case State.Search:
                searchTimer -= Time.deltaTime;
                transform.Rotate(0f, 80f * Time.deltaTime, 0f);
                if (searchTimer <= 0f)
                {
                    state = State.Patrol;
                    path.Clear();
                    pathIndex = 0;
                    waitTimer = 0f;
                }
                break;

            default:
                PatrolStep();
                break;
        }
    }

    void PatrolStep()
    {
        if (waitTimer > 0f)
        {
            waitTimer -= Time.deltaTime;
            return;
        }

        if (pathIndex >= path.Count)
        {
            // pick a new faraway cell to walk to
            for (int i = 0; i < 12; i++)
            {
                Vector2Int target = maze.RandomCell();
                if (PlanPath(target) && path.Count >= minPatrolDistance) return;
            }
            path.Clear();
            pathIndex = 0;
            return;
        }

        StepAlongPath(patrolSpeed);
        if (pathIndex >= path.Count) waitTimer = 0.8f;
    }

    // Plans a path from the ghost's cell. If the ghost is far from its cell centre it first walks to that centre.
    bool PlanPath(Vector2Int target)
    {
        Vector2Int from = maze.WorldToCell(transform.position);
        bool found = maze.FindPath(from, target, path);
        if (found && Flat(transform.position, maze.CellCenter(from)) > 0.6f) path.Insert(0, from);
        pathIndex = 0;
        return found;
    }

    void StepAlongPath(float speed)
    {
        Vector3 target = maze.CellCenter(path[pathIndex]);
        if (Flat(transform.position, target) < 0.5f)
        {
            pathIndex++;
            return;
        }
        MoveTo(target, speed);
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

    void MoveTo(Vector3 target, float speed)
    {
        Vector3 dir = target - transform.position;
        dir.y = 0f;
        if (dir.sqrMagnitude < 0.0001f) return;
        dir.Normalize();
        transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(dir), 8f * Time.deltaTime);
        controller.Move(dir * speed * Time.deltaTime + Vector3.down * 2f * Time.deltaTime);
    }

    static float Flat(Vector3 a, Vector3 b)
    {
        a.y = 0f; b.y = 0f;
        return Vector3.Distance(a, b);
    }
}
