using UnityEngine;

[RequireComponent (typeof(Renderer))]
public class InvisiblePlatform : MonoBehaviour
{
    private Renderer renderer;
    private int playerLayer = 0;
    
    void Start()
    {
        renderer = GetComponent<Renderer>();    
        renderer.enabled = false;
        playerLayer = LayerMask.NameToLayer("Default");
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.layer == playerLayer) {
            renderer.enabled = true;
        }
    }

    void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.layer == playerLayer) {
            renderer.enabled = false;
        }
    }
}
