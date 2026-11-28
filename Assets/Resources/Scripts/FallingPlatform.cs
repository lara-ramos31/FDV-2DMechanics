using System.Collections;
using UnityEngine;

[RequireComponent (typeof (Rigidbody2D))]
public class FallingPlatform : MonoBehaviour
{
    private Rigidbody2D rb;
    private int playerLayer = 0;
    private readonly WaitForSeconds waitForSeconds = new(0.5f);

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Kinematic;
        playerLayer = LayerMask.NameToLayer("Default");
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.layer == playerLayer)
        {
            StartCoroutine(TurnDynamic());
        }
    }

    IEnumerator TurnDynamic()
    {
        yield return waitForSeconds;
        rb.bodyType = RigidbodyType2D.Dynamic;
    }
}
