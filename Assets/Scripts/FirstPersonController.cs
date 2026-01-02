using UnityEngine;

public class FirstPersonController : MonoBehaviour
{
    [Header("Movement Settings")]
    public float walkSpeed = 5f;
    public float lookSpeed = 2f;
    public float jumpForce = 8f;

    [Header("Components")]
    public Camera playerCamera;

    private float rotationX = 0;
    private CharacterController controller;
    private Vector3 velocity;
    private bool isGrounded;

    void Start()
    {
        controller = GetComponent<CharacterController>();

        // Блокируем курсор в центре экрана
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        // Если камера не назначена - берём основную
        if (playerCamera == null)
            playerCamera = Camera.main;
    }

    void Update()
    {
        // === 1. ПРОВЕРКА ЗЕМЛИ ===
        isGrounded = controller.isGrounded;
        if (isGrounded && velocity.y < 0)
        {
            velocity.y = -2f; // небольшое прижатие к земле
        }

        // === 2. ВРАЩЕНИЕ КАМЕРЫ (МЫШЬ) ===
        float mouseX = Input.GetAxis("Mouse X") * lookSpeed;
        float mouseY = Input.GetAxis("Mouse Y") * lookSpeed;

        rotationX -= mouseY;
        rotationX = Mathf.Clamp(rotationX, -90f, 90f); // Ограничиваем взгляд вверх/вниз

        playerCamera.transform.localRotation = Quaternion.Euler(rotationX, 0, 0);
        transform.Rotate(Vector3.up * mouseX);

        // === 3. ДВИЖЕНИЕ (WASD) ===
        float moveX = Input.GetAxis("Horizontal");
        float moveZ = Input.GetAxis("Vertical");

        Vector3 move = (transform.right * moveX + transform.forward * moveZ).normalized;
        controller.Move(move * walkSpeed * Time.deltaTime);

        // === 4. ПРЫЖОК ===
        if (Input.GetButtonDown("Jump") && isGrounded)
        {
            velocity.y = Mathf.Sqrt(jumpForce * -2f * Physics.gravity.y);
        }

        // === 5. ГРАВИТАЦИЯ ===
        velocity.y += Physics.gravity.y * Time.deltaTime;
        controller.Move(velocity * Time.deltaTime);

        // === 6. ВЫХОД (ESC) ===
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
    }
}
