using System.Collections;
using Unity.VisualScripting;
using UnityEngine;


public class Trampoline : MonoBehaviour
{
    private Animator anim;
    private Rigidbody2D playerRb;
    public float jumpForce;

    private void Start()
    {
        anim = GetComponent<Animator>();
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            playerRb = collision.gameObject.GetComponent<Rigidbody2D>();
            anim.SetTrigger("Bounce");
        }
    }

    
    public void JumpUpdate()
    {
        if (playerRb != null)
        {
            playerRb.linearVelocity = new Vector2(playerRb.linearVelocity.x, 0);
            playerRb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
        }
    }
}







