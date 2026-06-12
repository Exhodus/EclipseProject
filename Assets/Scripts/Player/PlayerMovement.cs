
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    [Header("Inputs")]
    [SerializeField] private InputActionReference _moveRef;
    private InputAction _moveAction;
    [SerializeField] private InputActionReference _lookRef;
    private InputAction _lookAction;
    [SerializeField] private InputActionReference _sprintRef;
    private InputAction _sprintAction;
    [SerializeField] private InputActionReference _interactRef;
    private InputAction _interactAction;

    [Header("References")]
    [SerializeField] private Camera _camera;
    [SerializeField] private LayerMask _interactMask;

    [Header("Values")]
    [SerializeField] private float _cameraSensivility;
    [SerializeField] private float _cameraPitch;
    [SerializeField] private float _moveSpeed;
    [SerializeField] private float _raycastUp;

    private bool pickUpOnHand;
    private PickUp _pickedUpObject;


    private CharacterController _characterController;
    private void Awake()
    {
        _characterController = GetComponent<CharacterController>();

        _moveAction = _moveRef.action;
        _lookAction = _lookRef.action;
        _sprintAction = _sprintRef.action;

        _interactAction = _interactRef.action;
        _interactAction.performed += Interact;
    }

    private void OnDisable()
    {
        _interactAction.performed -= Interact;
    }

    private void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

    }

    private void Update()
    {
        Look();
        Move();
    }

    private void Look()
    {
        Vector2 inputValue = _lookAction.ReadValue<Vector2>();

        transform.Rotate(new Vector3(0, inputValue.x * _cameraSensivility, 0));
        
        _cameraPitch -= inputValue.y * _cameraSensivility;
        _cameraPitch = Mathf.Clamp(_cameraPitch, -45f, 45f);

        _camera.transform.localEulerAngles = new Vector3(_cameraPitch, 0, 0); 
    }

    private void Move()
    {
        Vector2 inputValue = _moveAction.ReadValue<Vector2>();

        Vector3 direction = transform.right * inputValue.x + transform.forward * inputValue.y;

        if (_sprintAction.IsPressed())
        {
            _characterController.Move(direction * (_moveSpeed * 1.2f)  * Time.deltaTime);
        }
        _characterController.Move(direction * _moveSpeed * Time.deltaTime);
    }


    private void Interact(InputAction.CallbackContext context)
    {
        Vector3 direction = (_camera.transform.forward + new Vector3(0, _raycastUp, 0)).normalized;


        RaycastHit hit;

        if (Physics.Raycast(_camera.transform.position, direction, out hit, 5f))
        {
            Debug.DrawLine(_camera.transform.position, hit.point, Color.red, 3f);
            
            if (!pickUpOnHand)
            {
                if (hit.collider.TryGetComponent<PickUp>(out PickUp pickupObject))
                {
                    pickUpOnHand = pickupObject.Interact();
                    _pickedUpObject = pickupObject;
                }
            }
            else
            {
                _pickedUpObject.Place(hit);
                pickUpOnHand = false;
            }
        }
    }
}
