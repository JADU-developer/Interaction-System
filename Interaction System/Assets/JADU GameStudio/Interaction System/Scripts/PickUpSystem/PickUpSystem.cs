using UnityEngine;

public class PickUpSystem : MonoBehaviour
{
    [SerializeField] private Transform PickUpPoint;
    private Rigidbody _PickedUpObject = null;
    private InteractionSystemActionMap inputActions;

    void Awake()
    {
        inputActions = new();
    }

    private void OnEnable()
    {
        inputActions.Enable();
    }

    void OnDisable()
    {
        inputActions.Disable();
    }

    void Update()
    {
        if (_PickedUpObject == null) return;
        _PickedUpObject.transform.position = PickUpPoint.position;
        if (inputActions.Player.Drop.WasPressedThisFrame())
        {
            Drop();
        }
    }



    public void PickUp(Rigidbody _objectRB)
    { 
        if (_PickedUpObject != null) return;

        _PickedUpObject = _objectRB;
        _PickedUpObject.GetComponent<Collider>().enabled = false;
        _PickedUpObject.transform.SetParent(PickUpPoint);
        _PickedUpObject.isKinematic = true;
    }

    private void Drop()
    {
        if (_PickedUpObject == null)
        {
            return;
        }
        _PickedUpObject.GetComponent<Collider>().enabled = true;
        _PickedUpObject.isKinematic = false;
        _PickedUpObject.transform.SetParent(null);
        _PickedUpObject = null;
    }

}
