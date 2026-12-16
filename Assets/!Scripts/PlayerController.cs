// Gives access to MonoBehaviour, CharacterController, Vector2, Vector3 and Time
using UnityEngine;
// Gives access to InputSystem and InputAction
using UnityEngine.InputSystem;

// Moves, turns and jumps the player, and sends them back to the start
public class PlayerController : MonoBehaviour
{
    // How fast the player walks, in units per second
    [SerializeField] private float moveSpeed = 5f;
    // How much the mouse turns the player
    [SerializeField] private float lookSensitivity = 0.1f;
    // Upward speed the moment the player jumps
    [SerializeField] private float jumpSpeed = 5f;
    // Gravity's pull, in units per second, per second
    [SerializeField] private float gravity = -9.81f;
    // The camera inside the player
    [SerializeField] private Transform cameraTransform;
    // Empty object at the player's feet
    [SerializeField] private Transform groundCheck;
    // Size of the sphere we check the ground with
    [SerializeField] private float groundCheckRadius = 0.3f;
    // Which layers count as ground
    [SerializeField] private LayerMask groundMask;
    // Fall below this height and you go back to the start
    [SerializeField] private float fallLimit = -10f;

    // The Character Controller on this object
    private CharacterController controller;
    // The Move, Look and Jump actions from InputSystem_Actions
    private InputAction moveAction;
    private InputAction lookAction;
    private InputAction jumpAction;
    // Up/down speed; gravity changes it every frame
    private Vector3 velocity;
    // How far the camera is tilted up or down, in degrees
    private float cameraPitch;
    // True when the player is standing on something
    private bool isGrounded;
    // Where the player started, for respawning
    private Vector3 startPosition;

    // Runs once when the game starts
    private void Start()
    {
        controller = GetComponent<CharacterController>();
        moveAction = InputSystem.actions.FindAction("Move");
        lookAction = InputSystem.actions.FindAction("Look");
        jumpAction = InputSystem.actions.FindAction("Jump");
        // Hide the mouse and keep it in the middle of the screen
        Cursor.lockState = CursorLockMode.Locked;
        // Remember where we started
        startPosition = transform.position;
    }

    // Runs every frame
    private void Update()
    {
        Look();
        Move();
        JumpAndFall();

        // Fell off the course: back to the start
        if (transform.position.y < fallLimit)
        {
            Respawn();
        }
    }

    // Turns the player with the mouse
    private void Look()
    {
        Vector2 lookInput = lookAction.ReadValue<Vector2>() * lookSensitivity;
        // Left and right turns the whole player
        transform.Rotate(Vector3.up * lookInput.x);
        // Up and down tilts only the camera
        cameraPitch -= lookInput.y;
        cameraPitch = Mathf.Clamp(cameraPitch, -85f, 85f);
        cameraTransform.localRotation = Quaternion.Euler(cameraPitch, 0f, 0f);
    }

    // Moves the player in the direction they're facing
    private void Move()
    {
        Vector2 moveInput = moveAction.ReadValue<Vector2>();
        Vector3 move = transform.forward * moveInput.y + transform.right * moveInput.x;
        controller.Move(move * moveSpeed * Time.deltaTime);
    }

    // Jumps when on the ground, and pulls the player down with gravity
    private void JumpAndFall()
    {
        isGrounded = Physics.CheckSphere(groundCheck.position, groundCheckRadius, groundMask);
        // On the ground and still falling: reset the fall speed
        if (isGrounded && velocity.y < 0f)
        {
            velocity.y = -2f;
        }
        // Space pressed while on the ground: jump
        if (jumpAction.WasPressedThisFrame() && isGrounded)
        {
            velocity.y = jumpSpeed;
        }
        // v = u + at
        velocity.y += gravity * Time.deltaTime;
        controller.Move(velocity * Time.deltaTime);
    }

    // Sends the player back to where they started; public so obstacles can call it
    public void Respawn()
    {
        // A Character Controller ignores position changes while it's on
        controller.enabled = false;
        transform.position = startPosition;
        velocity = Vector3.zero;
        controller.enabled = true;
    }
}