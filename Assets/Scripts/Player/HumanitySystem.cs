using System;
using UnityEngine;

public class HumanitySystem : MonoBehaviour
{
    private const float MIN_HUMANITY = 0f;
    private const float MAX_HUMANITY = 100f;

    [SerializeField] private float _startingHumanity = MAX_HUMANITY;

    public float Humanity { get; private set; }
    public event Action<float> OnHumanityChanged;

    private void Awake()
    {
        Humanity = Mathf.Clamp(_startingHumanity, MIN_HUMANITY, MAX_HUMANITY);
        OnHumanityChanged?.Invoke(Humanity);
    }

    public void AddHumanity(float amount)
    {
        SetHumanity(Humanity + amount);
    }

    public void RemoveHumanity(float amount)
    {
        SetHumanity(Humanity - amount);
    }

    private void SetHumanity(float value)
    {
        float clamped = Mathf.Clamp(value, MIN_HUMANITY, MAX_HUMANITY);
        if (Mathf.Approximately(clamped, Humanity))
        {
            return;
        }

        Humanity = clamped;
        OnHumanityChanged?.Invoke(Humanity);
    }
}
