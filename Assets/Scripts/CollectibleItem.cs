using UnityEngine;

public class CollectibleItem : MonoBehaviour, IInterActable
{
    public void Interact()
    {   
        Debug.Log("collectible collection attempt");
        if (CollectibleManager.Instance != null)
        {
            CollectibleManager.Instance.AddCollectible(1);
        }
        Destroy(gameObject);
    }
}