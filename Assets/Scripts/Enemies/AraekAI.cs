using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class AraekAI : MonoBehaviour
{
    private const float PURSUIT_DETECTION_STRENGTH = 0.35f;

    [SerializeField] private float _pursuitRadius = 30f;
    [SerializeField] private float _idleSpeed = 2.5f;
    [SerializeField] private float _chaseSpeed = 4.5f;

    private NavMeshAgent _navMeshAgent;
    private bool _hasReportedDetection;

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

        if (DetectionSystem.Instance == null || DetectionSystem.Instance.Player == null)
        {
            return;
        }

        float distanceToPlayer = Vector3.Distance(transform.position, DetectionSystem.Instance.Player.position);
        bool isPursuing = distanceToPlayer <= _pursuitRadius;

        _navMeshAgent.speed = isPursuing ? _chaseSpeed : _idleSpeed;
        if (isPursuing)
        {
            _navMeshAgent.SetDestination(DetectionSystem.Instance.Player.position);
            DetectionSystem.Instance.RegisterDetection(Time.deltaTime * PURSUIT_DETECTION_STRENGTH);

            if (!_hasReportedDetection && GameManager.Instance != null)
            {
                _hasReportedDetection = true;
                GameManager.Instance.ReportAraekDetection();
            }
        }
        else
        {
            _hasReportedDetection = false;
        }
    }
}

