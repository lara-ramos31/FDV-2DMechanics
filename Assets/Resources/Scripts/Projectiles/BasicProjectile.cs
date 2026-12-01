using UnityEngine;

[RequireComponent (typeof(Animator), typeof(Rigidbody2D))]
public class BasicProjectile : MonoBehaviour
{
    public float speed = 15.0f;
    public float destroyTime = 3.0f;
    private Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.linearVelocityX = speed;
        Destroy(gameObject, destroyTime);
    }

    void OnCollisionEnter2D(Collision2D collision) {
        Destroy(gameObject);
    }
}
