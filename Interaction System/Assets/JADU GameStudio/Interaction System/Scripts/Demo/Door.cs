using TMPro;
using UnityEngine;

public class Door : MonoBehaviour, IInteractable
{
    [SerializeField]private string interactionText = "[E] Open/Close";
    [SerializeField] private Animator doorAnimator;
    private bool _isOpen = false;

    public void AltInteract(Transform player)
    {
        
    }

    public string GetInteractionText()
    {
        return interactionText;
    }

    public void HoldInteract(Transform player, float HoldTime)
    {
        
    }

    public void Interact(Transform player)
    {
        _isOpen = !_isOpen;

        if (_isOpen)
        {
            doorAnimator.SetBool("IsOpen" , _isOpen);
        }
        else
        {
             doorAnimator.SetBool("IsOpen" , _isOpen);
        }

    }

    public void LookStart()
    {
       
    }
    public void LookEnd()
    {
        
    }

    public void HoldInteractEnd(Transform player)
    {
        
    }
}
