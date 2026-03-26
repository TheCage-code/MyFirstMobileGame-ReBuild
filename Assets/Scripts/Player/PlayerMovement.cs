using UnityEngine;
using UnityStandardAssets.CrossPlatformInput;
public class PlayerMovement : MonoBehaviour
{
    [SerializeField]
    float speed;
    [SerializeField]
    float jumpForce;

    int extraJumps = 1;
    float moveInput;    

    bool isGrounded;

    Animator anim;
    Rigidbody2D rb;
    SpriteRenderer sR;

    private void Awake()
    {
        anim = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
        sR = GetComponent<SpriteRenderer>();
    }
    private void Start()
    {
        isGrounded = true;
    }

   
    void Update()
    {
        moveInput = CrossPlatformInputManager.GetAxis("Horizontal");
        Jump();
    }
    private void FixedUpdate()
    {
        PlayerMove();
       
    }

    public void PlayerMove()
    {
        if (moveInput != 0)
        {
            anim.SetBool("Run", true);
        }
        else
        {
            anim.SetBool("Run", false);
        }
        
        rb.linearVelocity = new Vector2(moveInput * speed, rb.linearVelocity.y);
        Flip();
    }

    public void Flip()
    {
        if (moveInput > 0)
        {
            sR.flipX = false; 
        }
        else if (moveInput < 0)
        {
            sR.flipX = true;  
        }
    }
    public void Jump()
    {
        if(CrossPlatformInputManager.GetButtonDown("Jump") && (isGrounded || extraJumps >0))
        {
            anim.SetTrigger("Jump");
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
            if(!isGrounded)
            {
                anim.SetTrigger("DoubleJump");
                extraJumps--;
            }
            isGrounded = false;
            

        }   
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.collider.CompareTag("Ground"))
        {
            isGrounded = true;
           extraJumps = 1;

        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.collider.CompareTag("Ground"))
        {
            isGrounded = false;
        }
    }
}
