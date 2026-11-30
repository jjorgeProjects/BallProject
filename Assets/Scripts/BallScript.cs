using UnityEngine;
using UnityEngine.InputSystem;

public class BallScript : MonoBehaviour
{
    [Header("Parameters")]
    [SerializeField] private float force;
    [SerializeField] private float jumpForce;

    Rigidbody rb;
    InputAction move;

    Vector2 movement;

    Vector3 forceDirection;

    bool IsGrounded;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        move = GetComponent<PlayerInput>().actions["Move"];
    }

    void Update()
    {
        movement = move.ReadValue<Vector2>();
        forceDirection.x = movement.x * force;
        forceDirection.z = movement.y * force;
    }

    private void FixedUpdate()
    {
        rb.AddForce(forceDirection, ForceMode.Force);
    }

    public void Jump(InputAction.CallbackContext context)
    {
        if (context.performed && IsGrounded)
        {
            Debug.Log("Jumping");
            IsGrounded = false;
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
        }
    }

    private void OnTriggerEnter(Collider collision)
    {
        GameObject.FindGameObjectWithTag("MovingPlatform").GetComponent<MovingPlatform>().active = true;

        Physics.gravity = new Vector3(0f, -2.3f, 0f);
    }

    private void OnTriggerExit(Collider collision)
    {
        Physics.gravity = new Vector3(0f, -10f, 0f);
    }

    private void OnCollisionEnter(Collision collision)
    {
        IsGrounded = true;
    }

    private void OnCollisionExit(Collision collision)
    {
       
    }
}
