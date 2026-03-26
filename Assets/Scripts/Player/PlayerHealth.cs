using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

public class PlayerHealth : MonoBehaviour
{
    public float life;
    float immuneTime = 1f;
    float lastDamageTime;

    Animator anim;



    public GameObject[] hearts;
    void Start()
    {
        anim = GetComponent<Animator>();
    }

    
    void Update()
    {
        
        if (life < 1)
        {
            Destroy(hearts[0]);
            Destroy(gameObject);
            
        }
        else if(life < 2)
        {
            Destroy(hearts[1]);
        }
        else if (life < 3)
        {
            Destroy(hearts[2]);
        }
    }

    public void TakeDamage(int damage)
    {
        if (Time.time - lastDamageTime >= immuneTime)
        {
            life -= damage;
            anim.SetTrigger("TakeHit");
            lastDamageTime = Time.time;
        }

    }

}
