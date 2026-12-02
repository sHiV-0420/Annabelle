using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [Header("Movement")]
    public float speed = 5f;
    public float gravity = -9.81f;
    public float jumpHeight = 2f;
    public float smoothTime = 0.1f;

    [Header("TPP Camera")]
    public Transform playerCamera;
    public float mouseSensitivity = 100f;
    public float cameraDistance = 3f;
    public float cameraHeight = 2f;
    public Vector3 cameraOffset = new Vector3(0.5f, 2f, -3f); // right shoulder

    [Header("Ground")]
    public Transform groundCheck;
    public float groundDistance = 0.4f;
    public LayerMask groundMask;

    private CharacterController controller;
    private Animator anim;
    private Vector3 velocity;
    private bool isGrounded;

    private float xRotation = 0f;
    private float yRotation = 0f;
    private Vector3 currentMoveVelocity;
    private Vector3 moveDampVelocity;
    private float currentAnimX;
    private float currentAnimZ;

    void Start()
    {
        controller = GetComponent<CharacterController>();
        anim = GetComponent<Animator>();

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        MouseLook();
        Move();
        Jump();
    }

    void MouseLook()
    {
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity * Time.deltaTime;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity * Time.deltaTime;

        yRotation += mouseX;
        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, -40f, 60f);

        // Rotate player body left/right with mouse
        transform.rotation = Quaternion.Euler(0f, yRotation, 0f);

        // Camera follows behind player at offset
        if (playerCamera != null)
        {
            playerCamera.position = transform.position +
                transform.TransformDirection(cameraOffset);
            playerCamera.rotation = Quaternion.Euler(xRotation, yRotation, 0f);
        }
    }

    void Move()
    {
        isGrounded = Physics.CheckSphere(groundCheck.position, groundDistance, groundMask);

        if (isGrounded && velocity.y < 0)
            velocity.y = -2f;

        float h = Input.GetAxis("Horizontal");
        float v = Input.GetAxis("Vertical");

        // Move relative to camera direction
        Vector3 targetMove = transform.right * h + transform.forward * v;

        currentMoveVelocity = Vector3.SmoothDamp(
            currentMoveVelocity,
            targetMove * speed,
            ref moveDampVelocity,
            smoothTime
        );

        controller.Move(currentMoveVelocity * Time.deltaTime);

        // Animations
        currentAnimX = Mathf.Lerp(currentAnimX, h, Time.deltaTime * 8f);
        currentAnimZ = Mathf.Lerp(currentAnimZ, v, Time.deltaTime * 8f);
        anim.SetFloat("MoveX", currentAnimX);
        anim.SetFloat("MoveZ", currentAnimZ);

        // Gravity
        velocity.y += gravity * Time.deltaTime;
        controller.Move(velocity * Time.deltaTime);
    }

    void Jump()
    {
        if (Input.GetButtonDown("Jump") && isGrounded)
            velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
    }
}