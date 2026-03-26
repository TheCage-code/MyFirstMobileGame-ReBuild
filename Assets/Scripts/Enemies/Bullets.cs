using Unity.VisualScripting;
using UnityEngine;

public class Bullets : MonoBehaviour
{
    SpriteRenderer sR;
    Animator anim;
    public GameObject effect;
   

   

    private void Start()
    {
        sR = GetComponent<SpriteRenderer>();    
        anim = GetComponent<Animator>();    

       
    }
    private void Update()
    {
        DestroyBullet2();
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
           sR.enabled = false;

            collision.gameObject.GetComponent<PlayerHealth>().TakeDamage(1);
            Instantiate(effect, transform.position, Quaternion.identity);
            FindAnyObjectByType<Effect>().PlayAnim();
            Invoke("DestroyBullet", 0.01f);


        }

        if (collision.gameObject.CompareTag("Ground"))
        {
            sR.enabled = false;



            Instantiate(effect, transform.position, Quaternion.identity);
            
            FindAnyObjectByType<Effect>().PlayAnim();
            
            Invoke("DestroyBullet", 0.01f);

        }

    }

    public void DestroyBullet()
    {
        Destroy(gameObject);
    }
    public void DestroyBullet2()
    {
        Destroy(gameObject,2f);
    }





}
