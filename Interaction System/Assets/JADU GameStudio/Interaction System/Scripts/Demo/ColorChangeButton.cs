using UnityEngine;

public class ColorChangeButton : MonoBehaviour, IInteractable
{
    [SerializeField] private Material normalColor;
    [SerializeField] private Material pressedColor;

    [SerializeField] private MeshRenderer meshRenderer;
    [SerializeField] private Transform button;

    void Start()
    {
        meshRenderer.material = normalColor;
        button.transform.position = new Vector3(button.transform.position.x, 1.07f, button.transform.position.z);
    }


    public void AltInteract(Transform player)
    {

    }

    public string GetInteractionText()
    {
        return "[E] Hold";
    }

    public void HoldInteract(Transform player, float HoldTime)
    {
        if (meshRenderer.material != pressedColor)
        {
            meshRenderer.material = pressedColor;
             button.transform.position = new Vector3(button.transform.position.x, 0.97f, button.transform.position.z);
        }
    }

    public void HoldInteractEnd(Transform player)
    {
        meshRenderer.material = normalColor;
         button.transform.position = new Vector3(button.transform.position.x, 1.07f, button.transform.position.z);
    }

    public void Interact(Transform player)
    {

    }

    public void LookEnd()
    {

    }

    public void LookStart()
    {

    }
}
