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
