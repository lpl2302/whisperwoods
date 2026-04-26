using UnityEngine;

public class minigame_handler : MonoBehaviour
{
    
    private minigame_bucket_script[] buckets;
    public bool isComplete = false;

    void Awake()
    {
        
        buckets = GetComponentsInChildren<minigame_bucket_script>();
    }

    public void CheckCompletion()
    {
        if (isComplete) return;

        foreach (var bucket in buckets)
        {
            if (!bucket.HasBall())
            {
                return; 
            }
        }

        
        CompleteMinigame();
    }

    private void CompleteMinigame()
    {
        isComplete = true;
        Debug.Log("Minigame Complete!");

        if (CollectibleManager.Instance != null)
        {
            CollectibleManager.Instance.AddCollectible(10);
        }
        
    }
}