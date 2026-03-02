using UnityEngine;
using System.Collections;

public class CodeBumper : MonoBehaviour
{
    public float pushDistance = 1.5f;   // 推出去多远（改这里）
    public float pushTime = 0.08f;      // 推出去时间
    public float returnTime = 0.12f;    // 回来时间

    Vector3 startPos;
    bool isMoving = false;

    void Start()
    {
        startPos = transform.position; // 只记录一次初始位置
    }

    public void OnButtonPressed()
    {
        if (!isMoving)
            StartCoroutine(PushRoutine());
    }

    IEnumerator PushRoutine()
    {
        isMoving = true;

        Vector3 targetPos = startPos + transform.right * pushDistance;

        float t = 0;

        // 推出去
        while (t < 1)
        {
            t += Time.deltaTime / pushTime;
            transform.position = Vector3.Lerp(startPos, targetPos, t);
            yield return null;
        }

        // 拉回来
        t = 0;
        while (t < 1)
        {
            t += Time.deltaTime / returnTime;
            transform.position = Vector3.Lerp(targetPos, startPos, t);
            yield return null;
        }

        transform.position = startPos;
        isMoving = false;
    }
}