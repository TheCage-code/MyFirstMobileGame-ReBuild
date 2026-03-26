using UnityEngine;
using UnityEngine.SceneManagement;

public class NextLevelCondition : MonoBehaviour
{
   public int nextLevelCondition;
    
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        SetNextLevelCondition();
    }

    public void SetNextLevelCondition()
    {
        if(nextLevelCondition <= FindAnyObjectByType<GemsBank>().gemsCount)
        {
            SceneManager.LoadScene("LevelSelect");
            FindAnyObjectByType<GemsBank>().gemsCount = 0;
            
            
        }
           
    }
}
