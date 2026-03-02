using UnityEngine;

public class MoveBlockLimited : MonoBehaviour
{
    public enum MoveType { Horizontal, Vertical, Diagonal }
    public MoveType moveType;

    public float maxDistance = 3f;
    public float snapStep = 0.5f;

    Vector3 startPos;
    bool dragging = false;

    void Start()
    {
        startPos = transform.position;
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

    void Update()
    {
        if (!GameManager.isEditMode) return;
        if (!dragging) return;

        Vector3 mouseWorld = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        mouseWorld.z = transform.position.z;

        Vector3 offset = mouseWorld - startPos;

        switch (moveType)
        {
            case MoveType.Horizontal:
                offset = new Vector3(offset.x, 0, 0);
                break;

            case MoveType.Vertical:
                offset = new Vector3(0, offset.y, 0);
                break;

            case MoveType.Diagonal:
                float d = (offset.x + offset.y) * 0.5f;
                offset = new Vector3(d, d, 0);
                break;
        }

        offset = Vector3.ClampMagnitude(offset, maxDistance);

        offset.x = Mathf.Round(offset.x / snapStep) * snapStep;
        offset.y = Mathf.Round(offset.y / snapStep) * snapStep;

        transform.position = startPos + offset;
    }
}