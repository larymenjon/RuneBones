using System;
using System.Collections.Generic;
using UnityEngine;

public class RuneCollector : MonoBehaviour
{
    private const int FIRST_RUNE_INDEX = 0;

    [SerializeField] private Camera _playerCamera;
    [SerializeField] private HumanitySystem _humanitySystem;
    [SerializeField] private float _interactionDistance = 3f;
    [SerializeField] private float _collectHumanityCost = 3f;
    [SerializeField] private float _activationHumanityCost = 5f;
    [SerializeField] private LayerMask _interactionMask = ~0;

    private readonly List<RuneBase> _collectedRunes = new List<RuneBase>();

    public IReadOnlyList<RuneBase> CollectedRunes => _collectedRunes;
    public event Action<RuneBase> OnRuneCollected;
    public event Action<RuneBase> OnRuneActivated;

    private void Update()
    {
        if (GameManager.Instance != null && GameManager.Instance.CurrentState == GameState.Cutscene)
        {
            return;
        }

        if (Input.GetKeyDown(KeyCode.E))
        {
            TryCollectRune();
        }

        if (Input.GetKeyDown(KeyCode.Alpha1))
        {
            ActivateRuneAtIndex(FIRST_RUNE_INDEX);
        }
    }

    public void ActivateRuneAtIndex(int index)
    {
        if (index < 0 || index >= _collectedRunes.Count)
        {
            return;
        }

        RuneBase rune = _collectedRunes[index];
        rune.Activate(gameObject);
        OnRuneActivated?.Invoke(rune);
        _humanitySystem?.RemoveHumanity(_activationHumanityCost);
    }

    private void TryCollectRune()
    {
        if (_playerCamera == null)
        {
            return;
        }

        Ray ray = new Ray(_playerCamera.transform.position, _playerCamera.transform.forward);
        if (!Physics.Raycast(ray, out RaycastHit hit, _interactionDistance, _interactionMask))
        {
            return;
        }

        RuneBase rune = hit.collider.GetComponentInParent<RuneBase>();
        if (rune == null || rune.IsCollected)
        {
            return;
        }

        rune.Collect(gameObject);
        _collectedRunes.Add(rune);
        _humanitySystem?.RemoveHumanity(_collectHumanityCost);
        OnRuneCollected?.Invoke(rune);
    }
}

