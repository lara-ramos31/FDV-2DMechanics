using UnityEngine;

[RequireComponent (typeof(Animator), typeof(Rigidbody2D))]
public class BasicProjectile : MonoBehaviour
{
    public float speed = 15.0f;
    private Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.linearVelocityX = speed;
    }
}
