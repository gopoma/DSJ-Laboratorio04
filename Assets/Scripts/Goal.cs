using UnityEngine;

public class Goal : MonoBehaviour
{
    void Start()
    {
        
    }

    void Update()
    {
        
    }

    bool alreadyEnter = false;
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!alreadyEnter && other.CompareTag("Player"))
        {
            alreadyEnter = true;
            GameManager.onGoalReached();
        }
    }
}
