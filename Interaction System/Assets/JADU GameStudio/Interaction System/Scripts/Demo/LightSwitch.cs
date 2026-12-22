using System;
using UnityEngine;

public class LightSwitch : MonoBehaviour, IInteractable
{
    [SerializeField] private Light _light;
    public void AltInteract(Transform player)
    {

    }

    public string GetInteractionText()
    {
        return "[E] On/Off";
    }

    public void HoldInteract(Transform player, float HoldTime)
    {

    }

    public void HoldInteractEnd(Transform player)
    {

    }

    public void Interact(Transform player)
    {
        _light.gameObject.SetActive(!_light.gameObject.activeSelf);
    }

    public void LookEnd()
    {

    }

    public void LookStart()
    {

    }
}
