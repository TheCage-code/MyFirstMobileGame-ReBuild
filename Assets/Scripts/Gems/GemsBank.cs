using UnityEngine;
using TMPro;

public class GemsBank : MonoBehaviour
{
    public int gemsCount;
    public int gemsCountCondition;

    public TextMeshProUGUI gemsCountText;
    public TextMeshProUGUI gemsCountConditionText;


    void Start()
    {
        
        gemsCount = 0;
    }

    
    void Update()
    {
        
        gemsCountText.text = gemsCount.ToString()+" |";
        gemsCountConditionText.text = gemsCountCondition.ToString();
    }
}
