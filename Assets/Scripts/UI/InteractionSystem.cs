using UnityEngine;

public class InteractionSystem : MonoBehaviour
{
    [Header("Raycast")]
    [SerializeField] private Camera _camera;
    [SerializeField] private float _interactionRange = 2.5f;
    [SerializeField] private LayerMask _interactionLayer;

    [Header("UI")]
    [SerializeField] private InteractionPromptUI _promptUI;

    private IInteractable _currentTarget;

    private void Update()
    {
        if (GameManager.Instance != null && GameManager.Instance.CurrentState != GameState.Exploring)
        {
            ClearTarget();
            return;
        }

        ScanForTarget();

        if (_currentTarget != null && Input.GetKeyDown(KeyCode.E))
        {
            _currentTarget.Interact(this);
        }
    }

    private void ScanForTarget()
    {
        Ray ray = new Ray(_camera.transform.position, _camera.transform.forward);

        if (Physics.Raycast(ray, out RaycastHit hit, _interactionRange, _interactionLayer))
        {
            IInteractable interactable = hit.collider.GetComponent<IInteractable>();
            if (interactable != null)
            {
                if (interactable != _currentTarget)
                {
                    _currentTarget?.OnFocusLost();
                    _currentTarget = interactable;
                    _currentTarget.OnFocusGained();
                    _promptUI?.Show(_currentTarget.PromptText);
                }

                return;
            }
        }

        ClearTarget();
    }

    private void ClearTarget()
    {
        if (_currentTarget == null)
        {
            return;
        }

        _currentTarget.OnFocusLost();
        _currentTarget = null;
        _promptUI?.Hide();
    }
}
