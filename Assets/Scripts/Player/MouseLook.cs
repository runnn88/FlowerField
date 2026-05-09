using UnityEngine;

public class MouseLook : MonoBehaviour
{
    [Header("Sensitivity")]
    public float horizontalSensitivity = 0.05f;
    public float verticalSensitivity = 0.05f;

    [Header("References")]
    public Transform playerBody;

    private float xRotation = 0f;

    private PlayerInputActions inputActions;

    private void Awake()
    {
        inputActions = new PlayerInputActions();
    }

    private void OnEnable()
    {
        inputActions.Enable();
    }

    private void OnDisable()
    {
        inputActions.Disable();
    }

    void Update()
    {
        Vector2 lookInput =
            inputActions.Player.Look.ReadValue<Vector2>();

        // Scale raw mouse delta down heavily
        float mouseX = lookInput.x * horizontalSensitivity;
        float mouseY = lookInput.y * verticalSensitivity;

        // Vertical camera rotation
        xRotation -= mouseY;

        xRotation = Mathf.Clamp(xRotation, -90f, 90f);

        transform.localRotation =
            Quaternion.Euler(xRotation, 0f, 0f);

        // Horizontal player rotation
        playerBody.Rotate(Vector3.up * mouseX);
    }
}