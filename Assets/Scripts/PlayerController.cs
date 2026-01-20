using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [Header("Base setup")]
    public float walkingSpeed;
    public float sprintingSpeed;
    public float jumpSpeed;
    public float gravity;
    public float lookSpeed;
    public float lookXLimit;
    public float GroundDrag;
    public GameObject playerPrefab;

    CharacterController characterController;
    Vector3 moveDirection = Vector3.zero;
    float rotationX;

    public float maxSlopeAngle;
    private RaycastHit slopeHit;

    public float height;
    public LayerMask isGrounded;
    bool grounded;

    public Rigidbody rb;

    public float crouchSpeed;
    public float crouchY;
    public float standY;
    public KeyCode crouchKey = KeyCode.LeftControl;
    public KeyCode escapeKey = KeyCode.Escape;

    [HideInInspector]
    public bool canMove = true;

    [SerializeField]
    private float cameraYOffset = 0.4f;
    private Camera playerCamera;

    private Alteruna.Avatar _avatar;

    public MovementState state;

    public KeyCode sprintKey = KeyCode.LeftShift;

    public enum MovementState
    {
        Walking,
        Sprinting,
        Crouching,
        Sliding,
        Air,
    }

    void Start()
    {
        standY = transform.localScale.y;

        _avatar = GetComponent<Alteruna.Avatar>();

        if (!_avatar.IsMe)
            return;

        characterController = GetComponent<CharacterController>();
        playerCamera = Camera.main;
        playerCamera.transform.position = new Vector3(
            transform.position.x,
            transform.position.y + cameraYOffset,
            transform.position.z
        );

        playerCamera.transform.SetParent(transform);

        // Lock cursor
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        if (!_avatar.IsMe)
            return;

        bool isRunning = false;

        // Press Left Shift to run
        isRunning = Input.GetKey(KeyCode.LeftShift);

        // We are grounded, so recalculate move direction based on axis
        Vector3 forward = transform.TransformDirection(Vector3.forward);
        Vector3 right = transform.TransformDirection(Vector3.right);

        float curSpeedX = canMove
            ? (isRunning ? sprintingSpeed : walkingSpeed) * Input.GetAxis("Vertical")
            : 0;

        float curSpeedY = canMove
            ? (isRunning ? sprintingSpeed : walkingSpeed) * Input.GetAxis("Horizontal")
            : 0;

        float movementDirectionY = moveDirection.y;
        moveDirection = (forward * curSpeedX) + (right * curSpeedY);

        if (Input.GetButton("Jump") && canMove && characterController.isGrounded)
        {
            moveDirection.y = jumpSpeed;
        }

        else
        {
            moveDirection.y = movementDirectionY;
        }

        if (!characterController.isGrounded)
        {
            moveDirection.y -= gravity * Time.deltaTime;
        }

        // Move the controller
        characterController.Move(moveDirection * Time.deltaTime);

        // Player and Camera rotation
        if (canMove && playerCamera != null)
        {
            rotationX += -Input.GetAxis("Mouse Y") * lookSpeed;
            rotationX = Mathf.Clamp(rotationX, -lookXLimit, lookXLimit);
            playerCamera.transform.localRotation = Quaternion.Euler(rotationX, 0, 0);
            transform.rotation *= Quaternion.Euler(0, Input.GetAxis("Mouse X") * lookSpeed, 0);
        }

        grounded = Physics.Raycast(
            transform.position,
            Vector3.down,
            height * 0.5f + 0.2f,
            isGrounded
        );

        if (grounded)
            rb.drag = GroundDrag;

        else
            rb.drag = 0f;

        StateHandler();

        if (Input.GetKeyDown(crouchKey))
        {
            transform.localScale = new Vector3(
                transform.localScale.x,
                crouchY,
                transform.localScale.z
            );

            rb.AddForce(Vector3.down * 5f, ForceMode.Impulse);
        }
        if (Input.GetKeyUp(crouchKey))
        {
            transform.localScale = new Vector3(
                transform.localScale.x,
                standY,
                transform.localScale.z
            );
        }
        if (OnSlope())
        {
            rb.AddForce(GetSlopeMoveDirection() * moveDirection.magnitude * 20f, ForceMode.Force);
        }
    }

    public void StateHandler()
    {
        if (grounded && Input.GetKeyDown(crouchKey))
        {
            state = MovementState.Crouching;
        }

        if (grounded && Input.GetKey(sprintKey))
        {
            state = MovementState.Sprinting;
        }

        else if (grounded)
        {
            state = MovementState.Walking;
        }

        else
        {
            state = MovementState.Air;
        }
    }

    private bool OnSlope()
    {
        if (Physics.Raycast(transform.position, Vector3.down, out slopeHit, height * 0.5f + 0.3f))
        {
            float angle = Vector3.Angle(Vector3.up, slopeHit.normal);
            return angle < maxSlopeAngle && angle != 0;
        }
        
        return false;
    }

    private Vector3 GetSlopeMoveDirection()
    {
        return Vector3.ProjectOnPlane(moveDirection, slopeHit.normal).normalized;
    }
}
