using UnityEngine;

public class GoalFlag : MonoBehaviour
{
    public GameObject winPanel;
    public GameManager gameManager;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Ball"))
            return;

        gameManager.OnLevelComplete();
        Time.timeScale = 0;

        winPanel.SetActive(true);
    }
}