using UnityEngine;
using System.Collections;

public class CameraControl : MonoBehaviour
{
    public Transform target;
    public float smoothSpeed = 5f;
    public Vector3 offset;

    public Vector3 editPosition;   // 编辑模式默认位置
    public float editMoveSpeed = 12f;  // WASD移动速度

    bool followEnabled = false;

    void Update()
    {
        // 只有在编辑模式时才允许移动
        if (GameManager.isEditMode)
        {
            EditCameraMove();
        }
    }

    void LateUpdate()
    {
        if (!followEnabled || target == null)
            return;

        Vector3 desiredPosition = target.position + offset;
        desiredPosition.z = transform.position.z;

        transform.position = Vector3.Lerp(
            transform.position,
            desiredPosition,
            smoothSpeed * Time.deltaTime
        );
    }

    void EditCameraMove()
    {
        float h = Input.GetAxisRaw("Horizontal"); // A D
        float v = Input.GetAxisRaw("Vertical");   // W S

        Vector3 move = new Vector3(h, v, 0).normalized;

        transform.position += move * editMoveSpeed * Time.deltaTime;
    }

    public void StartFollow()
    {
        followEnabled = true;
    }

    public void StopFollow()
    {
        followEnabled = false;
    }

    public void GoToEditPosition()
    {
        followEnabled = false;
        StartCoroutine(SmoothMove(editPosition));
    }

    IEnumerator SmoothMove(Vector3 targetPos)
    {
        Vector3 startPos = transform.position;
        float t = 0;

        while (t < 1)
        {
            t += Time.deltaTime * 2f;
            transform.position = Vector3.Lerp(startPos, targetPos, t);
            yield return null;
        }
    }
}