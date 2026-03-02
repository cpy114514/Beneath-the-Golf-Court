using UnityEngine;

public class BumperForce : MonoBehaviour
{
    public float force = 15f;   // 推力大小

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (!collision.collider.CompareTag("Ball"))
            return;

        Rigidbody2D rb = collision.collider.GetComponent<Rigidbody2D>();

        // 按撞针朝向推
        Vector2 dir = transform.right;

        rb.velocity = Vector2.zero;   // 清除旧速度（防止叠加）
        rb.AddForce(dir * force, ForceMode2D.Impulse);
    }
}