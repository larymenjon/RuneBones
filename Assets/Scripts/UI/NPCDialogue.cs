using UnityEngine;

public class NPCDialogue : MonoBehaviour, IInteractable
{
    [Header("Identity")]
    [SerializeField] private string _npcName = "Erevan";
    [SerializeField] private string _promptText = "Talk";

    [Header("Dialogue")]
    [TextArea(2, 5)]
    [SerializeField] private string[] _lines;
    [SerializeField] private float _typingSpeed = 0.03f;

    [Header("Outline")]
    [SerializeField] private Renderer _renderer;
    [SerializeField] private Color _highlightColor = new Color(0.35f, 0.63f, 0.96f);

    public string PromptText => _promptText;

    public void OnFocusGained()
    {
        SetOutline(true);
    }

    public void OnFocusLost()
    {
        SetOutline(false);
    }

    public void Interact(InteractionSystem interactor)
    {
        if (_lines == null || _lines.Length == 0)
        {
            return;
        }

        DialogueManager.Instance?.StartDialogue(_npcName, _lines, _typingSpeed);
    }

    private void SetOutline(bool isActive)
    {
        if (_renderer == null)
        {
            return;
        }

        Material material = _renderer.material;
        material.SetFloat("_OutlineEnabled", isActive ? 1f : 0f);
        material.SetColor("_OutlineColor", _highlightColor);
    }
}
