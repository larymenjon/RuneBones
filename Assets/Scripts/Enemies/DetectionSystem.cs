using System;
using UnityEngine;

public class DetectionSystem : MonoBehaviour
{
    public static DetectionSystem Instance { get; private set; }

    [SerializeField] private Transform _player;
    [SerializeField] private float _globalAlertLevel;
    [SerializeField] private float _alertDecayPerSecond = 0.1f;
    [SerializeField] private float _playerNoiseLevel;

    public float GlobalAlertLevel => _globalAlertLevel;
    public Transform Player => _player;
    public float PlayerNoiseLevel => _playerNoiseLevel;

    public event Action<float> OnAlertLevelChanged;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    private void Update()
    {
        if (GameManager.Instance != null && GameManager.Instance.CurrentState == GameState.Cutscene)
        {
            return;
        }

        SetAlertLevel(_globalAlertLevel - _alertDecayPerSecond * Time.deltaTime);
    }

    public void RegisterDetection(float strength)
    {
        SetAlertLevel(_globalAlertLevel + strength);
    }

    public void SetPlayerNoiseLevel(float noiseLevel)
    {
        _playerNoiseLevel = Mathf.Clamp01(noiseLevel);
    }

    private void SetAlertLevel(float value)
    {
        float clamped = Mathf.Clamp01(value);
        if (Mathf.Approximately(clamped, _globalAlertLevel))
        {
            return;
        }

        _globalAlertLevel = clamped;
        OnAlertLevelChanged?.Invoke(_globalAlertLevel);
    }
}

