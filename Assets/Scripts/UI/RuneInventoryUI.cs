using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class RuneInventoryUI : MonoBehaviour
{
    [SerializeField] private RuneCollector _runeCollector;
    [SerializeField] private Transform _iconParent;
    [SerializeField] private GameObject _iconPrefab;

    private readonly List<GameObject> _icons = new List<GameObject>();

    private void Start()
    {
        if (_runeCollector != null)
        {
            _runeCollector.OnRuneCollected += HandleRuneCollected;
        }
    }

    private void OnDestroy()
    {
        if (_runeCollector != null)
        {
            _runeCollector.OnRuneCollected -= HandleRuneCollected;
        }
    }

    private void HandleRuneCollected(RuneBase rune)
    {
        if (_iconPrefab == null || _iconParent == null)
        {
            return;
        }

        GameObject icon = Instantiate(_iconPrefab, _iconParent);
        Text text = icon.GetComponentInChildren<Text>();
        if (text != null)
        {
            text.text = rune.DisplayName;
        }

        _icons.Add(icon);
    }
}
