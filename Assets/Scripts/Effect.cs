using UnityEngine;

public class Effect : MonoBehaviour
{
    SpriteRenderer sprite;
    Animator anim;
    void Start()
    {
        sprite = GetComponent<SpriteRenderer>();
        anim = GetComponent<Animator>();
        sprite.enabled = true;
    }

    
    void Update()
    {
        PlayAnim();
    }

    public void PlayAnim()
    {
        
       // anim.SetTrigger("Dead");
       Destroy(gameObject, 0.4f);
    }
    
}
