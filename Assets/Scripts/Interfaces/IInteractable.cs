using CarPhysics.Player;
namespace CarPhysics.Interfaces
{
    public interface IInteractable
    {
        void Interact(PlayerController player);

        bool CanInteract();

        string GetInteractionPrompt();
    }
}
