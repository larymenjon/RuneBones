using System;
using UnityEngine;

[RequireComponent(typeof(PlayerController))]
public class StealthSystem : MonoBehaviour
{
    private const float MIN_REFERENCE_SPEED = 0.1f;

    [SerializeField] private PlayerController _playerController;
    [SerializeField] private DetectionSystem _detectionSystem;
    [SerializeField] private float _maxReferenceSpeed = 7f;
    [SerializeField] private float _crouchNoiseMultiplier = 0.5f;
    [SerializeField] private float _idleNoiseFloor = 0.05f;

    public float NoiseLevel { get; private set; }
    public event Action<float> OnNoiseChanged;

    private void Reset()
    {
        _playerController = GetComponent<PlayerController>();
    }

    private void Awake()
    {
        if (_playerController == null)
        {
            _playerController = GetComponent<PlayerController>();
        }
    }

    private void OnEnable()
    {
        if (_playerController != null)
        {
            _playerController.OnMovementUpdated += HandleMovementUpdated;
        }
    }

    private void OnDisable()
    {
        if (_playerController != null)
        {
            _playerController.OnMovementUpdated -= HandleMovementUpdated;
        }
    }

    private void HandleMovementUpdated(float currentSpeed, bool isCrouching)
    {
        float speedRatio = Mathf.Clamp01(currentSpeed / Mathf.Max(MIN_REFERENCE_SPEED, _maxReferenceSpeed));
        float noise = Mathf.Max(_idleNoiseFloor, speedRatio);

        if (isCrouching)
        {
            noise *= _crouchNoiseMultiplier;
        }

        SetNoise(noise);
    }

    private void SetNoise(float value)
    {
        float noiseValue = Mathf.Clamp01(value);
        NoiseLevel = noiseValue;
        OnNoiseChanged?.Invoke(NoiseLevel);

        if (_detectionSystem != null)
        {
            _detectionSystem.SetPlayerNoiseLevel(noiseValue);
        }
    }
}
