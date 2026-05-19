using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class MortusAI : MonoBehaviour
{
    private const float PATROL_REACHED_THRESHOLD = 0.5f;
    private const float VISION_ANGLE_HALF_FACTOR = 0.5f;
    private const float VISION_DETECTION_STRENGTH = 0.5f;

    [SerializeField] private Transform[] _patrolPoints;
    [SerializeField] private float _visionRange = 14f;
    [SerializeField] private float _visionAngle = 60f;

    private NavMeshAgent _navMeshAgent;
    private int _currentPatrolIndex;

    private void Awake()
    {
        _navMeshAgent = GetComponent<NavMeshAgent>();
    }

    private void Update()
    {
        if (GameManager.Instance != null && GameManager.Instance.CurrentState == GameState.Cutscene)
        {
            return;
        }

        Patrol();
        CheckVision();
    }

    private void Patrol()
    {
        if (_patrolPoints == null || _patrolPoints.Length == 0)
        {
            return;
        }

        if (_navMeshAgent.remainingDistance <= PATROL_REACHED_THRESHOLD)
        {
            _navMeshAgent.SetDestination(_patrolPoints[_currentPatrolIndex].position);
            _currentPatrolIndex = (_currentPatrolIndex + 1) % _patrolPoints.Length;
        }
    }

    private void CheckVision()
    {
        if (DetectionSystem.Instance == null || DetectionSystem.Instance.Player == null)
        {
            return;
        }

        Vector3 toPlayer = DetectionSystem.Instance.Player.position - transform.position;
        float distanceToPlayer = toPlayer.magnitude;
        if (distanceToPlayer > _visionRange)
        {
            return;
        }

        float angle = Vector3.Angle(transform.forward, toPlayer.normalized);
        if (angle <= _visionAngle * VISION_ANGLE_HALF_FACTOR)
        {
            DetectionSystem.Instance.RegisterDetection(Time.deltaTime * VISION_DETECTION_STRENGTH);
        }
    }
}

