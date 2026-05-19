using UnityEngine;

public class AudioManager : MonoBehaviour
{
    private const float HUMANITY_NORMALIZATION = 100f;
    private const float LOW_HUMANITY_PITCH = 0.8f;
    private const float HIGH_HUMANITY_PITCH = 1.05f;
    private const float MIN_KING_VOICE_VOLUME = 0f;
    private const float MAX_KING_VOICE_VOLUME = 1f;

    [SerializeField] private DetectionSystem _detectionSystem;
    [SerializeField] private HumanitySystem _humanitySystem;
    [SerializeField] private AudioSource _ambienceLayer;
    [SerializeField] private AudioSource _tensionLayer;
    [SerializeField] private AudioSource _kingVoiceLayer;

    private void Start()
    {
        if (_detectionSystem != null)
        {
            _detectionSystem.OnAlertLevelChanged += HandleAlertLevelChanged;
            HandleAlertLevelChanged(_detectionSystem.GlobalAlertLevel);
        }

        if (_humanitySystem != null)
        {
            _humanitySystem.OnHumanityChanged += HandleHumanityChanged;
            HandleHumanityChanged(_humanitySystem.Humanity);
        }
    }

    private void OnDestroy()
    {
        if (_detectionSystem != null)
        {
            _detectionSystem.OnAlertLevelChanged -= HandleAlertLevelChanged;
        }

        if (_humanitySystem != null)
        {
            _humanitySystem.OnHumanityChanged -= HandleHumanityChanged;
        }
    }

    private void HandleAlertLevelChanged(float alert)
    {
        if (_tensionLayer != null)
        {
            _tensionLayer.volume = Mathf.Clamp01(alert);
        }
    }

    private void HandleHumanityChanged(float humanity)
    {
        float normalizedHumanity = humanity / HUMANITY_NORMALIZATION;

        if (_ambienceLayer != null)
        {
            _ambienceLayer.pitch = Mathf.Lerp(LOW_HUMANITY_PITCH, HIGH_HUMANITY_PITCH, normalizedHumanity);
        }

        if (_kingVoiceLayer != null)
        {
            _kingVoiceLayer.volume = Mathf.Lerp(MAX_KING_VOICE_VOLUME, MIN_KING_VOICE_VOLUME, normalizedHumanity);
        }
    }
}
