using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class VinculadoAI : MonoBehaviour
{
    private const float PATROL_REACHED_THRESHOLD = 0.5f;
    private const float MIN_NOISE_IMPACT = 0.05f;

    [SerializeField] private Transform[] _patrolPoints;
    [SerializeField] private float _hearingRadius = 10f;
    [SerializeField] private float _hearingSensitivity = 0.75f;
    [SerializeField] private Renderer[] _revealRenderers;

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
        ListenForNoise();
    }

    public void SetTemporarilyRevealed(bool value)
    {
        foreach (Renderer rendererItem in _revealRenderers)
        {
            if (rendererItem != null)
            {
                rendererItem.enabled = value;
            }
        }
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

    private void ListenForNoise()
    {
        if (DetectionSystem.Instance == null || DetectionSystem.Instance.Player == null)
        {
            return;
        }

        float distanceToPlayer = Vector3.Distance(transform.position, DetectionSystem.Instance.Player.position);
        if (distanceToPlayer > _hearingRadius)
        {
            return;
        }

        float noiseImpact = DetectionSystem.Instance.PlayerNoiseLevel * _hearingSensitivity * (1f - distanceToPlayer / _hearingRadius);
        if (noiseImpact > MIN_NOISE_IMPACT)
        {
            DetectionSystem.Instance.RegisterDetection(noiseImpact * Time.deltaTime);
        }
    }
}

