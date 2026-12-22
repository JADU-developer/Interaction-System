using System;
using UnityEngine;

public class InteractionSystem : MonoBehaviour
{
    [SerializeField] private Transform _PlayerCam;
    [SerializeField, Range(0f, 10f)] private float _interactionDistance = 3f;
    [SerializeField] private LayerMask _interactionLayer;
    [SerializeField, Range(0f, 1f)] private float _holdInteractStartThreshold = 0.2f;
    private float _currentHoldInteractTime = 0;

    private InteractionSystemActionMap _inputActions;
    private IInteractable _currentInteractable = null;

    public Action<IInteractable> OnCurrentInteractableChange;

    private void Awake()
    {
        _inputActions = new();
    }

    private void OnEnable()
    {
        _inputActions.Enable();
    }

    private void OnDisable()
    {
        _inputActions.Disable();
    }

    private void Update()
    {
        GetInteractable();
        if (_currentInteractable == null) return;


        if (_inputActions.Player.Interact.WasPressedThisFrame())
        {
            _currentInteractable.Interact(this.transform);
        }

        if (_inputActions.Player.AltInteract.WasPressedThisFrame())
        {
            _currentInteractable.AltInteract(this.transform);
        }

        if (_inputActions.Player.Interact.IsPressed())
        {
            _currentHoldInteractTime += Time.deltaTime;
            if (_currentHoldInteractTime > _holdInteractStartThreshold)
            {
                _currentInteractable.HoldInteract(this.transform, _currentHoldInteractTime);
            }
        }
        else if (_inputActions.Player.Interact.WasReleasedThisFrame())
        {
            _currentHoldInteractTime = 0;
            _currentInteractable.HoldInteractEnd(this.transform);
        }
    }

    private void GetInteractable()
    {
        if (Physics.Raycast(_PlayerCam.position, _PlayerCam.forward, out RaycastHit hit, _interactionDistance, _interactionLayer, QueryTriggerInteraction.Collide))
        {
            if (hit.collider.TryGetComponent(out IInteractable newInteractable))
            {
                if (_currentInteractable != null)
                {
                    if (_currentInteractable != newInteractable)
                    {
                        _currentInteractable.LookEnd();
                        _currentInteractable = newInteractable;
                        _currentInteractable.LookStart();

                        UpdateUI();
                    }
                }
                else
                {
                    if (_currentInteractable != null) _currentInteractable.LookEnd();
                    _currentInteractable = newInteractable;
                    _currentInteractable.LookStart();

                    UpdateUI();
                }
            }
        }
        else if (_currentInteractable != null)
        {
            _currentInteractable.LookEnd();
            if (_currentHoldInteractTime > _holdInteractStartThreshold) _currentInteractable.HoldInteractEnd(this.transform);
            _currentInteractable = null;
            UpdateUI();
        }
    }

    private void UpdateUI()
    {
        OnCurrentInteractableChange?.Invoke(_currentInteractable);
    }

}
