using UnityEngine;

public class PlayerCamera : MonoBehaviour
{
    [SerializeField] private float _sensX;
    [SerializeField] private float _sensY;
    [SerializeField] private Transform player;

    float _xRotation;
    float _yRotation;

    private InteractionSystemActionMap inputActions;

    private void Awake()
    {
        inputActions = new();
    }

    private void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
    }

    private void OnEnable()
    {
        inputActions.Enable();
    }

    private void OnDisable()
    {
        inputActions.Disable();
    }

    private void LateUpdate()
    {
        float mouseX = inputActions.Player.Look.ReadValue<Vector2>().x * Time.deltaTime * _sensX;
        float mouseY = inputActions.Player.Look.ReadValue<Vector2>().y * Time.deltaTime * _sensY;


        _yRotation += mouseX;
        _xRotation -= mouseY;

        _xRotation = Mathf.Clamp(_xRotation, -85, 85);

        transform.rotation = Quaternion.Euler(_xRotation, _yRotation, 0f);
        player.rotation = Quaternion.Euler(0, _yRotation, 0);
    }
}