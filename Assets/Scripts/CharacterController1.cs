//using UnityEditor.Callbacks;
using UnityEngine;

public class CharacterController1 : MonoBehaviour
{
    public float jumpStrength = 7.5f;
    public float movementSpeed = 8f;

    //private Vector2 movement = Vector2.zero;
    
    private Rigidbody2D rb;

    public Transform groundCheck;
    public LayerMask groundLayer;

    public int playerNumber;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = gameObject.GetComponent<Rigidbody2D>();
    }

    public bool isGrounded()
    {
        return Physics2D.OverlapCircle(groundCheck.position, 0.1f, groundLayer);
    }


    // Update is called once per frame
    void Update()
    {
        if (playerNumber == 1)
        {
            if (Input.GetKeyDown(KeyCode.W) && isGrounded())
            {
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpStrength);
            }
            if (Input.GetKey(KeyCode.A))
            {
                transform.position += transform.right * -movementSpeed * Time.deltaTime;
            }
            if (Input.GetKey(KeyCode.D))
            {
                transform.position += transform.right * movementSpeed * Time.deltaTime;
            }
        }
        else if (playerNumber == 2)
        {
            if (Input.GetKeyDown(KeyCode.UpArrow) && isGrounded())
            {
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpStrength);
            }
            if (Input.GetKey(KeyCode.LeftArrow))
            {
                transform.position += transform.right * -movementSpeed * Time.deltaTime;
            }
            if (Input.GetKey(KeyCode.RightArrow))
            {
                transform.position += transform.right * movementSpeed * Time.deltaTime;
            }
        }
        else if (playerNumber == 3)
        {
            if ((Input.GetKeyDown(KeyCode.G) || Input.GetKeyDown(KeyCode.Keypad8)) && isGrounded())
            {
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpStrength);
            }
            if (Input.GetKey(KeyCode.V) || Input.GetKey(KeyCode.Keypad4))
            {
                transform.position += transform.right * -movementSpeed * Time.deltaTime;
            }
            if (Input.GetKey(KeyCode.N) || Input.GetKey(KeyCode.Keypad6))
            {
                transform.position += transform.right * movementSpeed * Time.deltaTime;
            }
        }
        else if (playerNumber == 4)
        {
            if (Input.GetKeyDown(KeyCode.I) && isGrounded())
            {
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpStrength);
            }
            if (Input.GetKey(KeyCode.J))
            {
                transform.position += transform.right * -movementSpeed * Time.deltaTime;
            }
            if (Input.GetKey(KeyCode.L))
            {
                transform.position += transform.right * movementSpeed * Time.deltaTime;
            }
        }
        
    }
}
