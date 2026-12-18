using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;
public class PlayerMovement : MonoBehaviour
{
    private Rigidbody rb;
    public float Speed;
    public float rotationSpeed;
    private Vector2 movementValue;  
    private float lookValue;   
    private float pitchInput;
    public float jumpPower;
    private int jumps = 1;
    public int maxJumps;
    private bool onGround = true;
    public float fallForce;
    public Transform camera;
    public float verticalRotationSpeed;
    public float lookUpLimit;
    public float lookDownLimit;
    private float cameraPitch = 0f;
    public float jumpTimer;
    public float jumpCooldown;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Awake()
    {
       Cursor.visible = false;
       Cursor.lockState = CursorLockMode.Locked;

       rb = GetComponent<Rigidbody>();

       if (camera == null && Camera.main != null)
        {
            camera = Camera.main.transform;
        }
    }

    public void OnMove(InputValue value)
    {
        movementValue = value.Get<Vector2>()*Speed;
    }

    public void OnLook(InputValue value)
    {
        lookValue = value.Get<Vector2>().x*rotationSpeed;
        pitchInput += value.Get<Vector2>().y*verticalRotationSpeed;
    }

    public void OnJump(InputValue value)
    {
        if (jumpTimer > 0)
        {
            Debug.Log("not yet");
        }
        if (value.isPressed && jumps < maxJumps && jumpTimer <= 0f)
        {
            rb.AddForce(Vector3.up*jumpPower, ForceMode.Impulse);
            jumps +=1;
            jumpTimer = jumpCooldown;
            onGround = false;
        }
    }

    void OnCollisionStay(Collision c)
    {
        jumps = 1;
        onGround = true;
        if (jumpTimer > 0)
        {
            jumpTimer -= Time.deltaTime;
        } else if (jumpTimer > jumpCooldown)
        {
            jumpTimer = 0f;
        }
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        rb.AddRelativeForce(movementValue.x*Time.deltaTime, 
        0, 
        movementValue.y*Time.deltaTime);
        rb.AddRelativeTorque(0, lookValue*Time.deltaTime, 0);
        rb.AddForce(0, -fallForce, 0);
    }

    void LateUpdate()
    {
        cameraPitch -= pitchInput;
        pitchInput = 0f;
        cameraPitch = Mathf.Clamp(cameraPitch, lookDownLimit, lookUpLimit);

        if (camera != null)
        {
            camera.localRotation = Quaternion.Euler(cameraPitch, 0f, 0f);
        }
    }
}
