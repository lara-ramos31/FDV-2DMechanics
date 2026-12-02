# FDV-2DMechanics

*Fundamentos del Desarrollo de Videojuegos*' assignment: 2D platforming mechanics.

![The assignment's demo scene](Media/demo.gif)

> Reuse the Unity 2D project you've been working on. You'll be practicing mechanics that make use of the physics engine.

## Table of contents
1. [Jumping Mechanic](#jumping-mechanic)
    - [Step 1](#step-1)
    - [Step 2](#step-2)
    - [Step 3](#step-3)
2. [Platforming-related Mechanics](#platforming-related-mechanics)
    - [Jumping to a platform](#jumping-to-a-platform)
    - [Managing collisions with elements in a certain layer](#managing-collisions-with-elements-in-a-certain-layer)
    - [Invisible platforms becoming visible](#invisible-platforms-becoming-visible)
    - [Platform that falls or gets broken](#platform-that-falls-or-gets-broken)
3. [Collection Mechanic](#collection-mechanic)
4. [Shooting Mechanic](#shooting-mechanic)
    - [Sprite and visibility](#sprite-and-visibility)
    - [Hierarchy](#hierarchy)
    - [Automatic hiding](#automatic-hiding)
    - [Prefab and instantiation](#prefab-and-instantiation)
    - [Event-based shooting](#event-based-shooting)

## Jumping Mechanic

> This mechanic is achieved using physical objects by simply applying a force at the positive Y axis that pushes it up whenever a certain key is pressed. It is necessary to only allow the player when they are on the ground, since otherwise they will just fly off.

### Step 1

> Get the object's `Rigidbody2D` and apply a vertical force when the key you set in the Input Manager is pressed:
> ```c#
> if (Input.GetButtonDown("Jump")) {
> // Apply an upwards vertical force to perform the jump 
>   rb2D.AddForce(transform.up * thrust);
> }
> ```

For this first step I only had to slightly modify my [`PhysicsMovement`](Assets/Resources/Scripts/Player/PlayerMovement/PhysicsMovement.cs) script to use the `Input.GetButtonDown("Jump")` check instead of the vertical axis check:

```c#
void Update()
{
    float horizontalInput = Input.GetAxisRaw("Horizontal");
    float verticalInput = Input.GetButton("Jump") ? 1 : 0;
    movement.Set(horizontalInput, verticalInput);
    float distanceThisFrame = Vector2.Distance(restingPosition, transform.position);
    if (distanceThisFrame >= minWalkingDistance) {
        animator.SetBool("isWalking", true);
    } else {
        animator.SetBool("isWalking", false);
    }
    restingPosition = transform.position;
}
```

Then, `FixedUpdate()` takes care of applying the corresponding force:

```c#
void FixedUpdate()
{
    Vector2 forceVec = new(hForce * movement.x, vForce * movement.y);
    rb.AddForce(forceVec);
    if (movement.x > 0) { // facing right
        spriteRenderer.flipX = false;
    } else if (movement.x < 0) { // facing left
        spriteRenderer.flipX = true;
    }
}
```

The behaviour is exactly the same as before:

![The scene with the first jumping mechanic step](Media/jumping_step1.gif)

### Step 2

> In this section you must add code to manage jumping only when the player is on the ground. You'll have to add a tag to the ground so that we can identify it and activate/deactivate the jumping using a flag.
> ```c#
> if (Input.GetButton("Jump") && !isJumping) {
>   // Jump
>   // ...
>   // Deactivate the flag
>   isJumping = true;
> }
> // ...
> private void OnCollisionEnter2D(Collision2D other) {
>   // If the player collides with an object with the "ground" tag
>   {
>      // Activate the flag to allow jumping again
>      isJumping = false;
>      // Nullify the remaining velocity it had
>      rb2d.velocity = new Vector2(rb2d.velocity.x, 0);
>   }
> }
> ```

This next step is also quite simple, but instead of using tags I opted to use a `LayerMask` since I have two layers the player may walk on (`Obstacles` and `HarmfulEnv`):

```c#
//...
public bool isJumping = false;
[SerializeField] LayerMask jumpableMask;
//...

void Update()
{
    float horizontalInput = Input.GetAxisRaw("Horizontal");
    float verticalInput = 0f;
    if (Input.GetButton("Jump") && !isJumping) {
        verticalInput = 1f;
        isJumping = true;
    }
    movement.Set(horizontalInput, verticalInput);
    float distanceThisFrame = Vector2.Distance(restingPosition, transform.position);
    if (distanceThisFrame >= minWalkingDistance) {
        animator.SetBool("isWalking", true);
    } else {
        animator.SetBool("isWalking", false);
    }
    restingPosition = transform.position;
}

private void OnCollisionEnter2D(Collision2D other)
{
    if (((1 << other.gameObject.layer) & jumpableMask.value) != 0) {
        isJumping = false;
        rb.linearVelocityY = 0;
        Debug.Log("IMOLD");
    }
}
```

The layers that trigger this behaviour are set in the inspector:

![A screenshot of the inspector showing the jumpableMasks](Media/jump_step2_mask.png)

The jump is now an actual jump:

![The scene with the new jumping logic](Media/jumping_step2.gif)

### Step 3

> **Optional**: verify if the player is on the ground using a Raycast. For this, cast a ray from the feet of the player to the ground, and if there is a hit with an object of the "ground" layer we'll consider that the player is on the ground.

The previous method had a problem: colliding laterally with tiles marked as "ground" could trigger the collision logic. Using a raycast fixes it:

```c#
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
        rb.linearVelocityY = 0;
    }
    if (movement.x > 0) { // facing right
        spriteRenderer.flipX = false;
    } else if (movement.x < 0) { // facing left
        spriteRenderer.flipX = true;
    }
}
```

Note that I opted to use a BoxCast because a normal RayCast can't allow the player to jump when it is on the edge of the ground.

![The scene with the jump using boxcasts](Media/jumping_step3.gif)

## Platforming-related Mechanics

> Implement each of the mechanics in this section on the scene you've been working on until now.

### Jumping to a platform

> This mechanic is achieved with physics objects since we have to implement a jump. However, this time it is necessary to detect the collision with the platform and make the player's reference system a child of the platform's. This way we'll manage to make the player move on/with it. Using the same logic, when the player is no longer on the platform we'll have to unlink them from it. We will manage this whenever a certain event is triggered. Develop versions for both static and moving platforms.
> ```c#
> void OnCollisionExit2D(Collision2D collision)
> ```

For this task I created a moving platform that uses [my previous assignment's `BackAndForthObject` script](https://github.com/lara-ramos31/FDV-2DCamera/blob/main/Assets/Resources/Scripts/BackAndForthObject.cs). It belongs to the "Obstacles" layer. The collision logic uses a new `attachableMask` in [`PhysicsMovement`](Assets/Resources/Scripts/Player/PlayerMovement/PhysicsMovement.cs):

```c#
private void OnCollisionEnter2D(Collision2D collision)
{
    if (!collision.gameObject.activeInHierarchy) { return; }
    if (((1 << collision.gameObject.layer) & attachableMask.value) != 0) {
        transform.SetParent(collision.transform, true);
    }
}

private void OnCollisionExit2D(Collision2D collision)
{
    if (!collision.gameObject.activeInHierarchy) { return; }
    if (((1 << collision.gameObject.layer) & attachableMask.value) != 0) {
        transform.SetParent(null, true);
    }
}
```

The parenting logic applies neatly to both static and moving platforms.

![The scene with the moving platform](Media/moving_platform.gif)

### Managing collisions with elements in a certain layer

> We can use layers so that the collision effect is only taken into account whenever it belongs to a certain layer, or else they are discarded.
> ```c#
> void OnCollisionExit2D(Collision2D collision) {
>    if (collision.gameObject.layer != LayerMask.NameToLayer("NoCollis")) {
>       // Logic for the elements whenever they collide
>    }
> }
> ```

See the [previous step](#jumping-to-a-platform). I use layer masks as much as possible.

### Invisible platforms becoming visible

> We can manage this in a similar way to the previous case, only this time we want to manage the cases in which we belong to the invisible platforms layer. Once we detect the case, we'll execute the logic we want to perform, and even make the plarform visible if we consider it.
> ```c#
> void OnCollisionExit2D(Collision2D collision) {
>     if (collision.gameObject.layer == LayerMask.NameToLayer("PlatInv")) {
>         // Logic for the invisible platform collision
>     }
> }
> ```

Instead of cluttering the player's OnCollision events, I opted to create a new [`InvisiblePlatform`](Assets/Resources/Scripts/InvisiblePlatform.cs) script:

```c#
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
```

![The scene with the invisible platform](Media/invisible_platform.gif)

### Platform that falls or gets broken

> The player is physical, and the platform starts kinematic. When the player jumps to the platform we set a dynamic rigidbody to the platform, which will make it fall. We will activate a wait corutine: `yield return new WaitForSeconds(0.5f);`.

Again, I opted to make a specific [`FallingPlatform`](Assets/Resources/Scripts/FallingPlatform.cs) script:

```c#
using System.Collections;
using UnityEngine;

[RequireComponent (typeof (Rigidbody2D))]
public class FallingPlatform : MonoBehaviour
{
    private Rigidbody2D rb;
    private int playerLayer = 0;
    private WaitForSeconds waitForSeconds = new WaitForSeconds(0.5f);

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
            Debug.Log("eyeye");
            StartCoroutine(TurnDynamic());
        }
    }

    IEnumerator TurnDynamic()
    {
        yield return waitForSeconds;
        rb.bodyType = RigidbodyType2D.Dynamic;
    }
}
```

![The scene with the falling platform](Media/falling_platform.gif)

## Collection Mechanic

> The object collection will be performed implementing the collection logic in some of the collision events of the object. Sometimes it will update the UI, other times it will destroy the object, in others it will upgrade the player. In this task you must implement a mechanic in which the player collects objects that may reward them. In particular, it will increase their score, and after reaching a certain score the player's jump power will increase. The score must be shown continuously onscreen. The collected object will no longer be used.

Recall the [events assignment](https://github.com/lara-ramos31/FDV-2DEvents). There, I had implemented the collection logic inside the [`PlayerGameplay`](Assets/Resources/Scripts/Player/PlayerGameplay.cs), where colliding with objects of the "Collectable" layer would cause them to add points to the player, update the UI, and destroy the collected object. Here, I just update the logic to use layer masks:

```c#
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
}
```

![The scene with the updated collectable logic](Media/collectables.gif)

## Shooting Mechanic

> Develop the shooting action incrementally as it is indicated:

### Sprite and visibility

> Create a GameObject with a sprite for the projectile. Upon starting the game it must be deactivated (`SetActive(false)`). Add a UI button that activates it with `SetActive(true)`. Create a `Flight` animation for the projectile that is played when it is activated (the `Animator`'s default state). The player will have its own animations, at least with the `Idle -> Shoot` transition via a `Trigger`.

For the projectile, I used some sprites from Kenney's [Pixel Shmup pack](https://kenney.nl/assets/pixel-shmup), and used them for the corresponding "Flight" animation. Then, I selected two sprites from the character sheet and set up the player's "Shoot" animation state, which reached when a new `ShootTrigger` is set:

![A screenshot of the modified player animator](Media/shooting_step1_animator.png)

This step's entire logic is handled in the [PlayerGameplay](Assets/Resources/Scripts/Player/PlayerGameplay.cs), which adds the animator's `ShootTrigger` set/reset. Also, instead of adding a temporary (useless) UI element, I simply add a simpler temporary variable to point to the Bullet in the scene:

```c#
void Update()
{
    if (Input.GetButtonDown("Fire1")) {
        animator.ResetTrigger("ShootTrigger");
        animator.SetTrigger("ShootTrigger");
        bullet.SetActive(true);
    }
}
```

![The scene with the first step](Media/shooting_step1.gif)

### Hierarchy

> Set the projectile as the player's child and check that it moves with them. Make the projectile advance upon activating. Compare:
> - a. Disable the player's `SpriteRenderer` (`SpriteRenderer.enabled = false`).
> - b. Disable the player's `GameObject` with `SetActive(false)`.
> What happens with the projectile in each case? What if the player moves as the projectile flies?


In a [`BasicProjectile`](Assets/Resources/Scripts/Projectiles/BasicProjectile.cs) script I added the simple bullet advancing logic:

```c#
public class BasicProjectile : MonoBehaviour
{
    public float speed = 5.0f;
    private Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.linearVelocityX = speed;
    }
}
```

In case A, disabling the SpriteRenderer only hides the player onscreen, but its `gameObject` remains active and receiving updates. However, in case B disabling the player's `gameObject` stops it (and its children) from receiving updates, so the bullet also disappears:

![The scene showing the behaviour in both cases](Media/shooting_hierarchy.gif)

### Automatic hiding

> Make the projectile disable itself after some time (using a corutine) or upon finishing the animation (using an `Animation Event`). Synchronize the projectile shooting with the player's "`Shoot`" `Trigger`.

For this, I opted to go for the coroutine option, since I'd like a part of the animation to loop while the bullet flies:

```c#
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
```

![The scene with the timed projectile destruction](Media/shooting_timeddestruction.gif)

### Prefab and instantiation

> Convert the projectile into a prefab and remove it from the scene. From the player, instantiate it in a shooting point upon pressing the button, *without* making it the player's child. Destroy it automatically with `Destroy(gameObject, time)`  or upon colliding.

This time, I removed the coroutine to use the timed destruction. It also gets destroyed upon colliding:

```c#
void Start()
{
    rb = GetComponent<Rigidbody2D>();
    rb.linearVelocityX = speed;
    Destroy(gameObject, destroyTime);
}

void OnCollisionEnter2D(Collision2D collision) {
    Destroy(gameObject);
}
```

Inside [`PlayerGameplay`](Assets/Resources/Scripts/Player/PlayerGameplay.cs), upon shooting we instantiate the new `Bullet` prefab to the right of the player:

```c#
public GameObject bulletPrefab;
public Vector3 shootOffset = new(1f, 0f, 0f);

void Update()
{
    if (Input.GetButtonDown("Fire1")) {   
        Shoot();
    }
}

void Shoot()
{
    animator.ResetTrigger("ShootTrigger");
    animator.SetTrigger("ShootTrigger");
    Instantiate(
        bulletPrefab, 
        transform.position + shootOffset,
        bulletPrefab.transform.rotation);
}
```

![The scene with the new prefab shooting](Media/shooting_prefab.gif)

### Event-based shooting

> Substitute the UI button for whenever a "Shoot" key or button is pressed. Besides, when the player collides with a certain object, an event must be triggered. A player's `Launcher` component will be subscribed to that event and, upon receiving it, will instantiate the projectile.

This change requires moving the shooting logic to a [new `Launcher` script](Assets/Resources/Scripts/Player/Launcher.cs):

```c#
using UnityEngine;

[RequireComponent(typeof(Animator), typeof(PlayerGameplay))]
public class Launcher : MonoBehaviour
{
    // Components
    Animator animator;
    private PlayerGameplay player;
    public GameObject bulletPrefab;
    public Vector3 shootOffset = new(1f, 0f, 0f);

    void Start()
    {
        animator = GetComponent<Animator>();
        player = GetComponent<PlayerGameplay>();
        player.onShoot += Shoot;
    }
    
    void Shoot()
    {
        animator.ResetTrigger("ShootTrigger");
        animator.SetTrigger("ShootTrigger");
        Instantiate(
            bulletPrefab, 
            transform.position + shootOffset,
            bulletPrefab.transform.rotation);
    }
}
```

As we can see, it stores a reference to the [`PlayerGameplay`](Assets/Resources/Scripts/Player/PlayerGameplay.cs) script, which is in charge of handling gameplay-related events. As such, a few changes were necessary:

```c#
public delegate void Trigger();
public Trigger onShoot;

// ...

void Update()
{
    if (Input.GetButtonDown("Fire1")) {   
        onShoot?.Invoke();
    }
}

// ...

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
```

A new delegate was needed. It is the event that is fired when the player shoots, and it is what `Launcher` listens to. We only shoot when the shooting button is fired, or when we collide with an object inside the `GameplayTrigger` layer that also has the `Trigger.Shoot` tag. A red-ish object in the scene has both to showcase this behaviour:

![The scene with the final shooting mechanic](Media/shooting_events.gif)