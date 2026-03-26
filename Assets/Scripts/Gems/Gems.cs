using UnityEngine;

public class Gems : MonoBehaviour
{
    public GemsBank gemsBank;
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.CompareTag("Player"))
        {
            gemsBank.gemsCount++;
            Destroy(gameObject);
        }
    }

}
