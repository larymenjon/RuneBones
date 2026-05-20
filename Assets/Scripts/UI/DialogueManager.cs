using System.Collections;
using TMPro;
using UnityEngine;

public class DialogueManager : MonoBehaviour
{
    public static DialogueManager Instance { get; private set; }

    [Header("UI")]
    [SerializeField] private GameObject _dialoguePanel;
    [SerializeField] private TextMeshProUGUI _speakerNameText;
    [SerializeField] private TextMeshProUGUI _lineText;
    [SerializeField] private GameObject _continueIndicator;

    private string[] _currentLines;
    private string _currentSpeaker;
    private int _lineIndex;
    private float _typingSpeed;

    private Coroutine _typingCoroutine;
    private bool _isTyping;
    private bool _isDialogueOpen;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        _dialoguePanel.SetActive(false);
    }

    private void Update()
    {
        if (!_isDialogueOpen)
        {
            return;
        }

        if (Input.GetKeyDown(KeyCode.E) || Input.GetMouseButtonDown(0))
        {
            HandleAdvance();
        }
    }

    public void StartDialogue(string speakerName, string[] lines, float typingSpeed = 0.03f)
    {
        if (_isDialogueOpen || lines == null || lines.Length == 0)
        {
            return;
        }

        _currentSpeaker = speakerName;
        _currentLines = lines;
        _typingSpeed = typingSpeed;
        _lineIndex = 0;
        _isDialogueOpen = true;

        OpenPanel();
        ShowLine(_lineIndex);
    }

    private void HandleAdvance()
    {
        if (_isTyping)
        {
            SkipTyping();
            return;
        }

        _lineIndex++;
        if (_lineIndex < _currentLines.Length)
        {
            ShowLine(_lineIndex);
            return;
        }

        EndDialogue();
    }

    private void ShowLine(int index)
    {
        _continueIndicator?.SetActive(false);

        if (_typingCoroutine != null)
        {
            StopCoroutine(_typingCoroutine);
        }

        _typingCoroutine = StartCoroutine(TypeLine(_currentLines[index]));
    }

    private IEnumerator TypeLine(string line)
    {
        _isTyping = true;
        _lineText.text = string.Empty;

        foreach (char character in line)
        {
            _lineText.text += character;
            yield return new WaitForSeconds(_typingSpeed);
        }

        _isTyping = false;
        _continueIndicator?.SetActive(true);
    }

    private void SkipTyping()
    {
        if (_typingCoroutine != null)
        {
            StopCoroutine(_typingCoroutine);
        }

        _lineText.text = _currentLines[_lineIndex];
        _isTyping = false;
        _continueIndicator?.SetActive(true);
    }

    private void OpenPanel()
    {
        _dialoguePanel.SetActive(true);
        _speakerNameText.text = _currentSpeaker;

        if (GameManager.Instance != null)
        {
            GameManager.Instance.SetState(GameState.Dialogue);
        }

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    private void EndDialogue()
    {
        _isDialogueOpen = false;
        _dialoguePanel.SetActive(false);

        if (GameManager.Instance != null)
        {
            GameManager.Instance.SetState(GameState.Exploring);
        }

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }
}
