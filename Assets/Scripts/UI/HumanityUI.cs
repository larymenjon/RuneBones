using UnityEngine;
using UnityEngine.UI;

public class HumanityUI : MonoBehaviour
{
    private const float HUMANITY_NORMALIZATION = 100f;

    [SerializeField] private HumanitySystem _humanitySystem;
    [SerializeField] private Slider _humanitySlider;
    [SerializeField] private Image _vignetteOverlay;
    [SerializeField] private float _maxVignetteAlpha = 0.65f;

    private void Start()
    {
        if (_humanitySystem != null)
        {
            _humanitySystem.OnHumanityChanged += HandleHumanityChanged;
            HandleHumanityChanged(_humanitySystem.Humanity);
        }
    }

    private void OnDestroy()
    {
        if (_humanitySystem != null)
        {
            _humanitySystem.OnHumanityChanged -= HandleHumanityChanged;
        }
    }

    private void HandleHumanityChanged(float value)
    {
        float normalizedHumanity = value / HUMANITY_NORMALIZATION;
        if (_humanitySlider != null)
        {
            _humanitySlider.value = normalizedHumanity;
        }

        if (_vignetteOverlay != null)
        {
            Color overlayColor = _vignetteOverlay.color;
            overlayColor.a = Mathf.Lerp(_maxVignetteAlpha, 0f, normalizedHumanity);
            _vignetteOverlay.color = overlayColor;
        }
    }
}
