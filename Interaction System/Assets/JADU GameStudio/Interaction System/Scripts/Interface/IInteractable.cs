using UnityEngine;

public interface IInteractable
{
    public void Interact(Transform player);
    public void AltInteract(Transform player);
    public void HoldInteract(Transform player , float HoldTime);
    public void HoldInteractEnd(Transform player);
    public void LookStart();
    public void LookEnd();
    public string GetInteractionText();

}
