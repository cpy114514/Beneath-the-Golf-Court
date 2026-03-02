using UnityEngine;

public class DangerZone : MonoBehaviour
{
    public GameManager gameManager;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Ball"))
            return;

        gameManager.OnBallDead();
    }
}