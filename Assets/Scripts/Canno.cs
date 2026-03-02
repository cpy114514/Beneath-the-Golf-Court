using UnityEngine;

public class Cannon : MonoBehaviour
{
    public float launchForce = 20f;   // 发射力度
    public float cooldown = 0.2f;     // 冷却时间（防止重复触发）

    bool canFire = true;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!canFire) return;

        if (!other.CompareTag("Ball"))
            return;

        Rigidbody2D rb = other.GetComponent<Rigidbody2D>();

        // 关键：用加农炮的朝向
        Vector2 dir = transform.right;

        rb.velocity = Vector2.zero;
        rb.angularVelocity = 0;

        rb.AddForce(dir * launchForce, ForceMode2D.Impulse);

        StartCoroutine(CooldownRoutine());
    }

    System.Collections.IEnumerator CooldownRoutine()
    {
        canFire = false;
        yield return new WaitForSeconds(cooldown);
        canFire = true;
    }
}