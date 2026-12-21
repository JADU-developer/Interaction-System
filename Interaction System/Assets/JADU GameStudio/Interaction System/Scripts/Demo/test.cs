using UnityEngine;

public class test : MonoBehaviour, IInteractable
{
    [SerializeField] private Material HighlightMaterial;
    private MeshRenderer _renderer;
    private Material _originalMaterial;

    void Awake()
    {
        _renderer = GetComponent<MeshRenderer>();
        _originalMaterial = _renderer.material;
    }
    public string GetInteractionText()
    {
        return $"Interact {gameObject.name}";
    }

    public void HoldInteract(Transform player , float HoldTime)
    {
        Debug.Log($"Interacting from : {HoldTime}s");
    }

    public void Interact(Transform player)
    {
        Debug.Log($"interacted : {gameObject.name}");
    }

    public void LookStart()
    {
        Debug.Log($"Look Start {gameObject.name}");
        _renderer.material = HighlightMaterial;
    }
    public void LookEnd()
    {
        Debug.Log($"Looks End {gameObject.name}");
        _renderer.material = _originalMaterial;
    }

    public void AltInteract(Transform player)
    {
        Debug.Log($"Alt Interact {gameObject.name}");
    }
}
