using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))]
public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private float moveSpeed;
    [SerializeField] private float sprintRate;
    [SerializeField] private float jumpIntensity;
    [SerializeField] private float jumpCooldown;
    
    
    private Rigidbody rb;
    private InputAction movementButtons;
    private InputAction sprintButton;
    private InputAction jumpButton;
    private Vector3 move;
    private Vector3 input;
    private float jumpLast;
    private bool canJump;

    void Awake()
    {
        movementButtons = new InputAction("Move", InputActionType.Value);
        movementButtons.AddCompositeBinding("3DVector")
            .With("Forward", "<Keyboard>/w")
            .With("Backward", "<Keyboard>/s")
            .With("Right", "<Keyboard>/d")
            .With("Left", "<Keyboard>/a");
        movementButtons.AddBinding("<Gamepad>/leftStick");

        sprintButton = new InputAction("Sprint", InputActionType.Button);
        sprintButton.AddBinding("<Keyboard>/leftShift");

        jumpButton = new InputAction("Jump", InputActionType.Button);
        jumpButton.AddBinding("<Keyboard>/Space");
    }
    void OnEnable()
    {
        movementButtons.Enable();
        sprintButton.Enable();
        jumpButton.Enable();
    }
    void OnDisable()
    {
        movementButtons.Disable();
        sprintButton.Disable();
        jumpButton.Disable();
    }
    void Start()
    {
        rb = gameObject.GetComponent<Rigidbody>();
    }

    void Update()
    {
        jumpLast -= Time.deltaTime;
        input = Vector3.ClampMagnitude(movementButtons.ReadValue<Vector3>(), 1f);
        move = transform.right * input.x + transform.forward * input.z;

        if (!GameState.Instance.playerCanMove)
        {
            if (movementButtons.enabled) movementButtons.Disable();  
            if (jumpButton.enabled) jumpButton.Disable();
        } 
        if (GameState.Instance.playerCanMove)
        {
            if (!movementButtons.enabled) movementButtons.Enable();
            if (!jumpButton.enabled) jumpButton.Enable();
        }
        //Теперь можно в любом скрипте менять GameState.Instance.playerCanMove = (false/true)
                                                    //игрок может двигаться лишь когда это значение true
        
        if (jumpLast <= 0)
        {
            canJump = true;
        }
    }

    void FixedUpdate()
    {
        float baseSpeed = sprintButton.IsPressed() ? moveSpeed * sprintRate : moveSpeed;

        Vector3 velocity = move * baseSpeed;
        velocity.y = rb.linearVelocity.y;
        rb.linearVelocity = velocity;

        if(jumpButton.IsPressed() && canJump)
        {
            canJump = false;
            jumpLast = jumpCooldown;
            rb.AddForce(Vector3.up * jumpIntensity, ForceMode.Impulse);
        }
    }

}
