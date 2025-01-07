using UnityEngine;

public class LevelComplete : MonoBehaviour
{
    private bool levelCompleted = false;

    public void CompleteLevel()
    {
        if (!levelCompleted)
        {
            levelCompleted = true;
            if (LevelManager.instance != null)
            {
                LevelManager.instance.ProgressToNextLevel();
            }
            else
            {
                Debug.LogError("[LevelComplete] LevelManager instance not found!");
            }
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && !levelCompleted)
        {
            CompleteLevel();
        }
    }
}