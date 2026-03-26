using UnityEngine;
using System;
using System.Collections.Generic;

public class FlyEnemy : MonoBehaviour
{
    public GameObject bullet;
    public GameObject attackPoint;

    public float shootDelay = 2f;
    float shootTimer;
    void Start()
    {
        shootTimer = shootDelay;
    }

    
    void Update()
    {
        if(shootTimer > 0)
        {
            shootTimer -= Time.deltaTime;
        }
        else
        {
            Shoot();
            shootTimer = shootDelay;
        }
       
    }

    public void Shoot()
    {
        Instantiate(bullet, attackPoint.transform.position,Quaternion.identity); 
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            Destroy(gameObject);
        }
    }
}
