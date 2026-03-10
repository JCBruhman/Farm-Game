using System.Collections;
using System.Collections.Generic;
using Alteruna;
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
        Multiplayer.Instance.Connect();
        _avatar = GetComponent<Alteruna.Avatar>();

        // Safety: ensure avatar exists before checking ownership to avoid NRE in single-player/testing.
        if (_avatar == null || !_avatar.IsMe)
            return;

        characterController = GetComponent<CharacterController>();
        playerCamera = Camera.main;
        // Use the CharacterController's height as the standing height if available.
        if (characterController != null)
        {
            standY = characterController.height;
        }
        // Parent the camera to the player and reset its local transform so it faces forward.
        if (playerCamera != null)
        {
            playerCamera.transform.SetParent(transform);
            // Place camera at the specified Y offset relative to the player and clear any rotation.
            playerCamera.transform.localPosition = new Vector3(0f, cameraYOffset, 0f);
            playerCamera.transform.localRotation = Quaternion.identity;
        }

        // Lock cursor
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        rb = GetComponent<Rigidbody>();
        if (rb != null)
        {
            // We're driving movement with CharacterController. Make Rigidbody kinematic so physics forces
            // don't conflict with CharacterController.Move (prevents jitter and unintended pushes).
            rb.isKinematic = true;
        }
    }

    void Update()
    {

        if (_avatar == null || !_avatar.IsMe)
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
            playerCamera.transform.localRotation = Quaternion.Euler(rotationX, 0f, 0f);
            // Rotate the player around its local Y axis for mouse X movement. Using Rotate
            // avoids quaternion accumulation issues from multiplying rotations directly.
            transform.Rotate(0f, Input.GetAxis("Mouse X") * lookSpeed, 0f, Space.Self);
        }

        grounded = Physics.Raycast(
            transform.position,
            Vector3.down,
            height * 0.5f + 0.2f,
            isGrounded
        );

        // If a Rigidbody exists, keep drag tuned when grounded. If it's kinematic this is a no-op.
        if (rb != null)
        {
            rb.drag = grounded ? GroundDrag : 0f;
        }

        StateHandler();

        // Crouch: adjust CharacterController height/center and keep any CapsuleCollider(s) in sync.
        if (Input.GetKeyDown(crouchKey))
        {
            ApplyHeight(crouchY);
            // Move camera down a bit for visual effect
            if (playerCamera != null)
            {
                playerCamera.transform.localPosition = new Vector3(
                    playerCamera.transform.localPosition.x,
                    cameraYOffset - (standY - crouchY),
                    playerCamera.transform.localPosition.z
                );
            }
        }
        if (Input.GetKeyUp(crouchKey))
        {
            ApplyHeight(standY);
            if (playerCamera != null)
            {
                playerCamera.transform.localPosition = new Vector3(
                    playerCamera.transform.localPosition.x,
                    cameraYOffset,
                    playerCamera.transform.localPosition.z
                );
            }
        }
        if (OnSlope())
        {
            // Use CharacterController movement for slope sliding instead of adding Rigidbody forces
            if (characterController != null)
            {
                Vector3 slopeMove = GetSlopeMoveDirection() * moveDirection.magnitude * 20f * Time.deltaTime;
                characterController.Move(slopeMove);
            }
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


    private void ApplyHeight(float targetHeight)
    {
        if (characterController == null)
            return;

        float previousHeight = characterController.height;

        // Set the CharacterController height and center.
        characterController.height = targetHeight;
        characterController.center = new Vector3(
            characterController.center.x,
            targetHeight / 2f,
            characterController.center.z
        );

        // Update any CapsuleCollider components on this GameObject or children so physics colliders match.
        CapsuleCollider[] capsules = GetComponentsInChildren<CapsuleCollider>();
        foreach (var cap in capsules)
        {
            cap.height = targetHeight;
            // Keep the capsule center consistent with the CharacterController's center in local space.
            cap.center = characterController.center;
        }

        // Nudge the CharacterController by half the height difference so the bottom remains stable.
        float heightDiff = targetHeight - previousHeight;
        if (Mathf.Abs(heightDiff) > 0.0001f)
        {
            // Move by half the change. If the height decreases, this moves the controller down.
            Vector3 move = new Vector3(0f, heightDiff / 2f, 0f);
            characterController.Move(move);
        }
    }
}