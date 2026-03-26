using UnityEngine;

public class BodyDamage : MonoBehaviour
{


   /* private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            // Oyuncuya hasar ver
            collision.GetComponent<PlayerHealth>().TakeDamage(1);
        }
    }*/


    private void OnCollisionEnter2D(Collision2D collision) 
{
    if (collision.gameObject.CompareTag("Player"))
    {
       
        Vector2 hitPoint = collision.contacts[0].point;
        Vector2 bodyCenter = transform.position;
        
        
        if (hitPoint.y > bodyCenter.y + 0.1f) 
        {
            return;
        }
        else 
        {
            collision.gameObject.GetComponent<PlayerHealth>().TakeDamage(1);
        }
    }
}
}
