public interface IInteractable
{
    string GetPrompt();       // e.g. "Pick up Sonic the Hedgehog"
    void OnInteract(PlayerInteractor interactor);
}