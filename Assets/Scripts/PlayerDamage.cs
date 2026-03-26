using UnityEngine;

public class PlayerDamage : MonoBehaviour
{
    public float jumpForce;
    Animator anim;
    private void Start()
    {
        anim = GetComponentInParent<Animator>();
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {

            collision.gameObject.GetComponent<Rigidbody2D>().linearVelocity = Vector2.up * jumpForce;
            anim.SetTrigger("TakeHit");
            Invoke("Die", 0.5f);
            
            
        }
    }
    public void Die()
    {
        Destroy(transform.parent.gameObject);
    }
    
}
