using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class PinPull : MonoBehaviour
{
    public float maxPullDistance = 2f;
    public float snapStep = 0.5f;

    Rigidbody2D rb;

    Vector3 localStartPos;
    bool dragging = false;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        localStartPos = transform.localPosition;
    }

    void OnMouseDown()
    {
        if (!GameManager.isEditMode) return;
        dragging = true;
    }

    void OnMouseUp()
    {
        dragging = false;
    }

    void FixedUpdate()
    {
        if (!GameManager.isEditMode) return;
        if (!dragging) return;

        Vector3 mouseWorld = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        mouseWorld.z = transform.position.z;

        // 沿父物体方向滑动
        Vector3 dir = transform.parent.up.normalized;

        float distance = Vector3.Dot(mouseWorld - transform.parent.position, dir);

        distance = Mathf.Clamp(distance, 0, maxPullDistance);
        distance = Mathf.Round(distance / snapStep) * snapStep;

        Vector3 targetLocal = localStartPos + Vector3.up * distance;
        Vector3 targetWorld = transform.parent.TransformPoint(targetLocal);

        rb.MovePosition(targetWorld);
    }
}