using System;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    public GameState CurrentState { get; private set; } = GameState.Exploring;

    public event Action<GameState> OnGameStateChanged;
    public event Action OnPlayerDetectedByAraek;

    public bool IsPlayerFree => CurrentState == GameState.Exploring;
    public bool IsPlayerLocked => CurrentState != GameState.Exploring;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public void SetState(GameState state)
    {
        if (state == CurrentState)
        {
            return;
        }

        CurrentState = state;
        OnGameStateChanged?.Invoke(CurrentState);
    }

    public void ReportAraekDetection()
    {
        SetState(GameState.Detected);
        OnPlayerDetectedByAraek?.Invoke();
    }
}

public enum GameState
{
    Exploring,
    Detected,
    Dialogue,
    Cutscene
}
