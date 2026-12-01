using UnityEngine;

public class PlayerGameplay : MonoBehaviour
{

    // Variables
    public const float maxHealth = 100;
    [SerializeField] LayerMask collectableLayerMask;
    [SerializeField] LayerMask harmfulLayerMask;
    LayerMask triggerLayerMask;
    private float health = maxHealth;
    private float score = 0;

    // Events
    public delegate void FloatChanged(float val);
    public FloatChanged onHealthChange; // val is new health
    public FloatChanged onScoreChange; // val is new score
    public delegate void CollectedItem();
    public CollectedItem onKeyCollected;
    public delegate void Trigger();
    public Trigger onShoot;

    void Start()
    {
        triggerLayerMask = (1 << LayerMask.NameToLayer("GameplayTrigger"));
        onHealthChange?.Invoke(health);
        onScoreChange?.Invoke(score);
    }

    void Update()
    {
        if (Input.GetButtonDown("Fire1")) {   
            onShoot?.Invoke();
        }
    }

    public void ApplyDamage(float damage)
    {
        health -= damage;
        if (health < 0) { health = 0; }
        onHealthChange?.Invoke(health);
    }

    public void AddScore(float delta)
    {
        score += delta;
        if (score < 0) { score = 0; }
        onScoreChange?.Invoke(score);
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        int bitmask_layer = 1 << collision.gameObject.layer;
        if ((bitmask_layer & harmfulLayerMask) > 0) {
            ApplyDamage(10);            
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        int bitmask_layer = 1 << other.gameObject.layer;
        if ((bitmask_layer & collectableLayerMask) > 0) {
            if (other.gameObject.CompareTag("Collectable.Key")) {
                onKeyCollected?.Invoke();
            } else {
                AddScore(50);
            }
            Destroy(other.gameObject);
        }
        if ((bitmask_layer & triggerLayerMask) != 0) {
            if (other.gameObject.CompareTag("Trigger.Shoot")) {
                onShoot?.Invoke();
            }
        }
    }
}