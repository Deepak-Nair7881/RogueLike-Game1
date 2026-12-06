using UnityEngine;
using UnityEngine.InputSystem;
public class PlayerAttack : MonoBehaviour
{
    private Vector2 mouseaim;
    // public float meleeRange = 1f;
    // public float meleeRadius = 0.5f;
    private PlayerStats stats;
    public Bullet bulletPrefab;
    public float nextShootTime=0f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        stats=GetComponent<PlayerStats>();
    }
    public void OnMouseAim(InputAction.CallbackContext context)
    {
        mouseaim = context.ReadValue<Vector2>();
    }
    public void OnMelee(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            Vector2 worldMousePos = Camera.main.ScreenToWorldPoint(mouseaim);
            Vector2 direction = (worldMousePos - (Vector2)transform.position).normalized;
            Vector2 attackPoint=(Vector2)transform.position+direction*stats.meleeRange;
            if(Physics2D.OverlapCircle(attackPoint, stats.meleeRadius, LayerMask.GetMask("Enemy")))
            {
                Debug.Log("Hit something!");
            }
        }
    }
    public void OnShoot(InputAction.CallbackContext context)
    {
        if(!context.performed)return;
        if(Time.time < nextShootTime) return;
        nextShootTime = Time.time + stats.fireCooldown;
        Vector2 worldMousePos = Camera.main.ScreenToWorldPoint(mouseaim);
        Vector2 direction = (worldMousePos - (Vector2)transform.position).normalized;
        Bullet bullet = Instantiate(bulletPrefab, transform.position, Quaternion.identity);
        bullet.Launch(direction, stats.rngdamage, true,stats.bulletspeed);
            
        
    }
    // Update is called once per frame
    void Update()
    {
        
    }
}
