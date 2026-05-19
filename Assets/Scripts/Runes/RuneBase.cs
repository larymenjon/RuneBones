using UnityEngine;

public abstract class RuneBase : MonoBehaviour
{
    [SerializeField] private string _runeId;
    [SerializeField] private string _displayName;

    public string RuneId => string.IsNullOrWhiteSpace(_runeId) ? name : _runeId;
    public string DisplayName => string.IsNullOrWhiteSpace(_displayName) ? RuneId : _displayName;
    public bool IsCollected { get; private set; }

    public virtual void Collect(GameObject collector)
    {
        IsCollected = true;
        gameObject.SetActive(false);
    }

    public abstract void Activate(GameObject activator);
}
