using UnityEngine;

public class minigame_bucket_script : MonoBehaviour
{
    private int ballCount = 0;
    private minigame_handler handler;

    void Start()
    {
        // Find the handler in parent
        handler = GetComponentInParent<minigame_handler>();
    }

    public bool HasBall()
    {
        return ballCount > 0;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Ball"))
        {
            ballCount++;
            handler.CheckCompletion();
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Ball"))
        {
            ballCount = Mathf.Max(0, ballCount - 1);
        }
    }
}