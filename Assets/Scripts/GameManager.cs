using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static bool isEditMode = true;

    public CameraControl cam;
    public GameObject ball;

    Vector3 ballStartPos;

    void Start()
    {
        // 关键：进入场景时自动解锁
        isEditMode = true;

        ballStartPos = ball.transform.position;

        // 相机回编辑位置
        cam.GoToEditPosition();
    }

    public void OnStartButton()
    {
        isEditMode = false;
        cam.StartFollow();
    }

    public void OnBallDead()
    {
        isEditMode = true;

        // 相机回编辑位置
        cam.GoToEditPosition();

        // 重置球
        Rigidbody2D rb = ball.GetComponent<Rigidbody2D>();
        rb.velocity = Vector2.zero;
        rb.angularVelocity = 0;
        ball.transform.position = ballStartPos;
    }

    public void ResetLevel()
    {
        isEditMode = true;

        // 相机回编辑位置
        cam.GoToEditPosition();

        // 重置球
        Rigidbody2D rb = ball.GetComponent<Rigidbody2D>();
        rb.velocity = Vector2.zero;
        rb.angularVelocity = 0;
        ball.transform.position = ballStartPos;
    }
    public void OnLevelComplete()
    {
        isEditMode = false;

        cam.StopFollow();

        Rigidbody2D rb = ball.GetComponent<Rigidbody2D>();
        rb.velocity = Vector2.zero;
        rb.angularVelocity = 0;
    }
}