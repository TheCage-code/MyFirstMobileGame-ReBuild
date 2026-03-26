using UnityEngine;

public class Platform : MonoBehaviour
{
    [SerializeField] float speed;



    int i;
    public Transform[] points;
    
    Rigidbody2D rb;
    
    Vector2 currentPos;
    void Start()
    {
        
        rb = GetComponent<Rigidbody2D>();
        

    }


    void Update()
    {

        Movement();
        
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
        transform.position = Vector2.MoveTowards(transform.position, points[i].transform.position, speed * Time.deltaTime);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if(collision.gameObject.CompareTag("Player"))
        {
            collision.gameObject.transform.SetParent(transform);
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            collision.gameObject.transform.SetParent(null);
        }
    }


}
