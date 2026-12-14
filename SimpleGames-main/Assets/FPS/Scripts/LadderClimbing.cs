
using UnityEngine;
using UnityEngine.InputSystem;

public class LadderClimbing : MonoBehaviour
{
    public float climbSpeed = 3f;

    private Rigidbody rb;
    private bool touchingLadder;
    private bool originalGravity;
    private float climbInput;

    public bool IsOnLadder => touchingLadder;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        originalGravity = rb.useGravity;
    }

    void Update()
    {
        if (!touchingLadder || Keyboard.current == null)
            return;

        climbInput = 0f;

        if (Keyboard.current.wKey.isPressed)
        {
            climbInput = 1f;
        }
        else if (Keyboard.current.sKey.isPressed)
        {
            climbInput = -1f;
        }
    }

    void FixedUpdate()
    {
        if (!touchingLadder)
            return;

        rb.linearVelocity = new Vector3(
            0f,
            climbInput * climbSpeed,
            0f
        );
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Ladder"))
        {
            touchingLadder = true;
            climbInput = 0f;

            rb.useGravity = false;
            rb.linearVelocity = Vector3.zero;
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Ladder"))
        {
            touchingLadder = false;
            climbInput = 0f;

            rb.useGravity = originalGravity;
        }
    }
}
