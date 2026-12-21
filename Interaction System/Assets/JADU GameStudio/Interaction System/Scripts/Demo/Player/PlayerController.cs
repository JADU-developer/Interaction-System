using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    [SerializeField] private float _speed = 10f;
    private InteractionSystemActionMap inputActions;
    private CharacterController characterController;

    private void Awake()
    {
        inputActions = new();
        characterController = GetComponent<CharacterController>();
    }
    private void OnEnable()
    {
        inputActions.Enable();
    }

    private void OnDisable()
    {
        inputActions.Disable();
    }

    private void Update() 
    {
        Move();
    }

    private void Move()
    {
        Vector2 inputVector = inputActions.Player.Move.ReadValue<Vector2>();
        Vector3 moveDirection = transform.forward * inputVector.y + transform.right * inputVector.x; 
        characterController.Move(moveDirection * Time.deltaTime * _speed);
    }

}
