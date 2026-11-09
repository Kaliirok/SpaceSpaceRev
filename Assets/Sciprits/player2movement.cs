using UnityEngine;
using UnityEngine.InputSystem;

public class player2movement : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private float moveSpeed1 = 5f;
    private Rigidbody2D rb1;
    private Vector2 moveInpu1t;
    public float degrees = 10f;
    void Start()
    {
        rb1 = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        rb1.linearVelocity = moveInpu1t * moveSpeed1;
        if (Keyboard.current.rightArrowKey.isPressed)
        {
            transform.Rotate(0, 0, -degrees);
        }
        if (Keyboard.current.leftArrowKey.isPressed)
        {
            transform.Rotate(0, 0, degrees);

        }
        if (Keyboard.current.upArrowKey.isPressed)
        {
            //Moving by translation 

            //transform.Translate(Vector3.down*moveSpeed);
            //rb.AddForce(-transform.up * moveforce);
        }
    }
    public void Move1(InputAction.CallbackContext context)
    {
        
    }
}
