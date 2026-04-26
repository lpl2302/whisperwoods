using UnityEngine;
using TMPro; 

public class CollectibleManager : MonoBehaviour
{    public static CollectibleManager Instance;

    //keeps track of total score.
    public int collectedCount = 0;
    
    [Header("UI Reference")]
    public TextMeshProUGUI scoreText; 

    private void Awake(){
        
        if (Instance == null)
        {
            Instance = this;}

        }

    public void AddCollectible(int amount = 1)
    {
        collectedCount += amount;
        
        Debug.Log("Collected: " + collectedCount);
        
        if (scoreText != null)
        {
            scoreText.text = "Collectibles: " + collectedCount.ToString();
        }
    }
}