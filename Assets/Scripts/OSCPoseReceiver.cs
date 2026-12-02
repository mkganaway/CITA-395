using UnityEngine;
using extOSC;
using TMPro; // Required for TextMeshPro UI

public class OSCPoseReceiver : MonoBehaviour
{
    [Header("OSC Settings")]
    [SerializeField] private OSCReceiver receiver;

    [Header("Target Player Settings")]
    [SerializeField] private CharacterController characterController;
    [SerializeField] private float moveSpeed = 6f;    // Units per second
    [SerializeField] private float turnSpeed = 45f;   // Degrees per second (lower = slower turn)
    [SerializeField] private float gravity = 2f; 

    [Header("HUD Settings")]
    [SerializeField] private TMP_Text statusText;     // Assign your Canvas TextMeshPro object here
    [SerializeField] private string idleText = "";    // Leave empty to hide text when stopped

    // Stores current movement direction to apply continuously in Update
    private Vector3 currentMoveDirection = Vector3.zero;
    private float movementResetTimer = 0f;
    private const float RESET_TIMEOUT = 0.2f; // Time before stopping if no new OSC messages arrive

    private void Awake()
    {
        if (receiver == null)
            receiver = GetComponent<OSCReceiver>();

        if (characterController == null)
            TryGetComponent(out characterController);
    }
    private void Start()
    {
        if (receiver == null)
            receiver = GetComponent<OSCReceiver>();

        UpdateStatusText(idleText);

        // Bind address paths sent by Python script
        receiver.Bind("/Forward", OnReceiveForward);
        receiver.Bind("/Right", OnReceiveRight);
        receiver.Bind("/Left", OnReceiveLeft);

        // Optional: If Python sends a custom string value like "/Direction" with a payload string
        receiver.Bind("/Direction", OnReceiveDirectionString);
    }

    private void Update()
    {
        if (characterController == null)
        {
            if (!TryGetComponent(out characterController))
                return;
        }
        Vector3 motion = Vector3.zero; // how we may move

        // Smoothly move the player frame-by-frame
        if (currentMoveDirection != Vector3.zero)
        {
            // Move forward
            if (currentMoveDirection == Vector3.forward)
            {
                motion = characterController.transform.forward * moveSpeed; UpdateStatusText("Forward");
            }
            // Turn left or right
            else
            {
                float turnDirection = currentMoveDirection.x; // 1 is right, -1 is left
                characterController.transform.Rotate(Vector3.up, turnDirection * turnSpeed * Time.deltaTime, Space.World); UpdateStatusText(turnDirection > 0 ? "Turning Right" : "Turning Left");
            }

            // Clear movement if Python stops sending pose signals
            movementResetTimer += Time.deltaTime;
            if (movementResetTimer > RESET_TIMEOUT)
            {
                currentMoveDirection = Vector3.zero;
                UpdateStatusText(idleText);
            }
        }
        // wee bit of gravity
        motion = motion + Vector3.down * gravity;
        characterController.Move(motion * Time.deltaTime);
    }

    // Triggered when /Forward signal is received
    private void OnReceiveForward(OSCMessage message)
    {
        SetDirection(Vector3.forward);
    }

    // Triggered when /Right signal is received
    private void OnReceiveRight(OSCMessage message)
    {
        SetDirection(Vector3.right);
    }

    // Triggered when /Left signal is received
    private void OnReceiveLeft(OSCMessage message)
    {
        SetDirection(Vector3.left);
    }

    // Extract value directly if Python sends string values (e.g., oscout.sendMessage("/Direction", "forward"))
    private void OnReceiveDirectionString(OSCMessage message)
    {
        if (message.Values.Count > 0)
        {
            string moveValue = message.Values[0].StringValue.ToLower();

            switch (moveValue)
            {
                case "forward":
                    SetDirection(Vector3.forward);
                    break;
                case "right":
                    SetDirection(Vector3.right);
                    break;
                case "left":
                    SetDirection(Vector3.left);
                    break;
            }
        }
    }

    private void SetDirection(Vector3 direction)
    {
        currentMoveDirection = direction;
        movementResetTimer = 0f; // Reset timeout counter whenever a valid frame arrives
    }

    private void UpdateStatusText(string message)
    {
        if (statusText != null && statusText.text != message)
        {
            statusText.text = message;
        }
    }
}