using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;

public class DontDestroy : MonoBehaviour
{
   public static DontDestroy instance;

    void Awake()
    {
        if(instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
        
    }



}
