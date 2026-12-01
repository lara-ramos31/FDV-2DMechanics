using System.Collections;
using UnityEngine;

[RequireComponent (typeof(Animator), typeof(Rigidbody2D))]
public class BasicProjectile : MonoBehaviour
{
    public float speed = 15.0f;
    private Rigidbody2D rb;
    private WaitForSeconds waitForSeconds = new(2f);

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.linearVelocityX = speed;
        StartCoroutine(TimedDestroy());
    }

    IEnumerator TimedDestroy()
    {
        yield return waitForSeconds;
        Destroy(gameObject);
    }
}
