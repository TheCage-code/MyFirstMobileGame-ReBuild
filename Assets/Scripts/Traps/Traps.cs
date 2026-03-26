using UnityEngine;

public class Traps : MonoBehaviour
{
    public float damageInterval = 1f;
    private float nextDamageTime = 0f;

    private void OnCollisionStay2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player") && Time.time >= nextDamageTime)
        {
            collision.gameObject.GetComponent<PlayerHealth>().TakeDamage(1);
            nextDamageTime = Time.time + damageInterval;
        }
    }


}
