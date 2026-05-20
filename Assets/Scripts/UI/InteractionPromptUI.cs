using TMPro;
using UnityEngine;

public class InteractionPromptUI : MonoBehaviour
{
    [SerializeField] private GameObject _panel;
    [SerializeField] private TextMeshProUGUI _promptText;
    [SerializeField] private string _keyHint = "[E] ";

    private void Awake()
    {
        _panel.SetActive(false);
    }

    public void Show(string text)
    {
        _promptText.text = _keyHint + text;
        _panel.SetActive(true);
    }

    public void Hide()
    {
        _panel.SetActive(false);
    }
}
