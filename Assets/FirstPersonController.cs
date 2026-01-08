using System.Collections;
using System.Collections.Generic;
using UnityEngine;
 
public class FirstPersonController : MonoBehaviour
{
    [Header("Movement")]
    public float movementSpeed;
    public float groundDrag;

    [Header("Ground Check")]
    public float playerheight;
    public LayerMask whatIsGround;
    bool isGrounded;

    public Transform orientation;
    float horizontalInput;
    float verticalInput;
    Vector3 moveDirection;
    Rigidbody rb;
 
    CharacterController characterController;
 
    private Alteruna.Avatar _avatar;
 
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.freezeRotation = true;

        _avatar = GetComponent<Alteruna.Avatar>();
 
        characterController = GetComponent<CharacterController>();
    }
 
    void Update()
    {
        if (!_avatar.IsMe)
            return;

        // Ground Check
        isGrounded = Physics.Raycast(transform.position, Vector3.down, playerheight * 0.5f + 0.2f, whatIsGround);

        if (isGrounded)
        {
            rb.drag = groundDrag;
        }
        else
        {
            rb.drag = 0;
        }
        // Press Escape to unlock the cursor so the player can interact with UI/OS.
        // Clicking the left mouse button will re-lock the cursor for gameplay.
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
        else if (Input.GetMouseButtonDown(0) && Cursor.lockState != CursorLockMode.Locked)
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }

        MyInput();
    }
    private void MyInput()
    {
        horizontalInput = Input.GetAxis("Horizontal");
        verticalInput = Input.GetAxis("Vertical");
    }
    private void MovePlayer()
    {
        moveDirection = orientation.forward * verticalInput + orientation.right * horizontalInput;
        rb.AddForce(moveDirection.normalized * movementSpeed, ForceMode.Force);
    }
    private void FixedUpdate()
    {
        if (!_avatar.IsMe)
            return;

        MovePlayer();
    }
}
 