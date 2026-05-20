public interface IInteractable
{
    string PromptText { get; }

    void OnFocusGained();
    void OnFocusLost();
    void Interact(InteractionSystem interactor);
}
