using System;
using Mono.Cecil.Cil;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;

[RequireComponent(
    typeof(SpriteRenderer), 
    typeof(Animator),
    typeof(Rigidbody2D)
)]
public class PhysicsMovement : MonoBehaviour
{
    public const float baseHForce = 9f;
    public const float stealthHForce = 6.7f;
    public bool isStealthy = false;
    public float hForce = baseHForce;
    public float vForce = 285.0f;
    public float minWalkingDistance = 0.001f;
    public float jumpSeconds = 1.3f;
    public bool isJumping = false;
    private Vector2 movement;
    private SpriteRenderer spriteRenderer;
    private Animator animator;
    private Rigidbody2D rb;
    private BoxCollider2D collider;
    private Vector2 restingPosition;
    [SerializeField] LayerMask jumpableMask;
    [SerializeField] LayerMask attachableMask;
    [SerializeField] float groundRaycastOffset = 0.666f;
    private float groundBoxcastWidth;

    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        animator = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
        collider = GetComponent<BoxCollider2D>();
        groundBoxcastWidth = collider.size.x;
        restingPosition = transform.position;
    }

    void Update()
    {
        float horizontalInput = Input.GetAxisRaw("Horizontal");
        movement.Set(horizontalInput, 0f);
        float distanceThisFrame = Vector2.Distance(restingPosition, transform.position);
        if (distanceThisFrame >= minWalkingDistance) {
            animator.SetBool("isWalking", true);
        } else {
            animator.SetBool("isWalking", false);
        }
        restingPosition = transform.position;
    }

    void FixedUpdate()
    {
        float verticalInput = 0f;
        if (Input.GetButton("Jump") && !isJumping) {
            verticalInput = 1f;
            isJumping = true;
        }
        Vector2 forceVec = new(hForce * movement.x, vForce * verticalInput);
        rb.AddForce(forceVec);
        var hit = Physics2D.BoxCast(
            transform.position, 
            new Vector2(groundBoxcastWidth, 0.1f),
            0, -transform.up, 
            groundRaycastOffset, jumpableMask);
        if (hit) {
            isJumping = false;
        }
        if (movement.x > 0) { // facing right
            spriteRenderer.flipX = false;
        } else if (movement.x < 0) { // facing left
            spriteRenderer.flipX = true;
        }
    }

    public void ToggleStealth()
    {
        isStealthy = !isStealthy;
        if (isStealthy) {
            hForce = stealthHForce;
        } else {
            hForce = baseHForce;
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (!collision.gameObject.activeInHierarchy) { return; }
        int bitmask_layer = 1 << collision.gameObject.layer;
        if ((bitmask_layer & attachableMask.value) != 0) {
            transform.SetParent(collision.transform, true);
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (!collision.gameObject.activeInHierarchy) { return; }
        int bitmask_layer = 1 << collision.gameObject.layer;
        if ((bitmask_layer & attachableMask.value) != 0) {
            transform.SetParent(null, true);
        }
    }
}
