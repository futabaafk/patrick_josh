using Unity.Mathematics;
using UnityEngine;
using UnityEngine.InputSystem;

public class CameraSettings : MonoBehaviour
{
    [Header("Positions")]
    [SerializeField] private Vector3 headOffset = new Vector3(0f, 1.6f, 0f); 
    [SerializeField] private Vector3 thirdPersonOffset = new Vector3(0f, 0f, -5f);

    [Header("Mouse look")]
    [SerializeField] private float sensitivity = 0.1f;
    [SerializeField] private float minPitch = -80f;
    [SerializeField] private float maxPitch = 80f;
    private bool firstView;
    private float yaw;
    private float pitch;
    private Transform player;
    private InputAction switchView;
    private InputAction look;
    

    void Awake()
    {
        switchView = new InputAction("SwitchView", InputActionType.Button);
        switchView.AddBinding("<Keyboard>/Tab");

        look = new InputAction("Look", InputActionType.Value, "<Mouse>/delta");
    }
    void OnEnable()
    {
        switchView.Enable();
        look.Enable();
    }
    void OnDisable()
    {
        switchView.Disable();
        look.Disable();
    }
    void Start()
    {
        player = GameObject.FindWithTag("Player").transform;
        yaw = player.eulerAngles.y;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        if (switchView.WasPressedThisFrame()) firstView = !firstView;

        if (Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
        
        if (Cursor.lockState != CursorLockMode.Locked) return;

        Vector2 delta = look.ReadValue<Vector2>();
        yaw += delta.x * sensitivity;
        pitch -= delta.y * sensitivity;
        pitch = Mathf.Clamp(pitch, minPitch, maxPitch);

        player.rotation = Quaternion.Euler(0f, yaw, 0f);
    }
    void LateUpdate()
    {
        Quaternion rot = Quaternion.Euler(pitch, yaw, 0f);
        Vector3 head = player.position + headOffset;
        if (firstView)
        {
            transform.position = head;
        }
        else
        {
            transform.position = head + rot * thirdPersonOffset;
        }
        
        transform.rotation = rot;
    }
}
