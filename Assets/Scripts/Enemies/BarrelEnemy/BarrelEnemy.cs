using UnityEngine;

public class BarrelEnemy : MonoBehaviour
{
    [SerializeField] float speed;
   


    int i;
    public Transform[] points;
    Animator anim;
    Rigidbody2D rb;
    SpriteRenderer sR;
    Vector2 currentPos;
    void Start()
    {
        anim = GetComponent<Animator>();    
        rb = GetComponent<Rigidbody2D>();
        sR = GetComponent<SpriteRenderer>();

    }

    
    void Update()
    {
        
        Movement();
        Flip();
        currentPos = transform.position;
        if (Vector2.Distance(transform.position, points[i].position) < 0.02f)
        {
                       
            i++;
            if (i == points.Length)
            {
                i = 0;
            }
        }
    }

    public void Movement()
    {
        transform.position = Vector2.MoveTowards(transform.position, points[i].transform.position,speed*Time.deltaTime );
    }
    public void Flip()
    {
        
        if (transform.position.x > currentPos.x)
        {
            sR.flipX = true;
        }
        else if (transform.position.x < currentPos.x)
        {
            sR.flipX = false;
        }
    }
}
