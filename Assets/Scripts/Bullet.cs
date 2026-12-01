using UnityEngine;

public class Bullet : MonoBehaviour
{
    public Rigidbody2D rb;
    
    public float lifeTime = 3f;
    public int damage;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        rb=GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    public void Launch(Vector2 dir,int damage,bool isPlayerBullet,float bulletspeed)
    {
        gameObject.layer=LayerMask.NameToLayer(isPlayerBullet?"Player_Projectile":"Enemy_Projectile");
        rb.linearVelocity = dir * bulletspeed;
        this.damage = damage;
    }
    void OnTriggerEnter2D(Collider2D hit)
    {
        if(hit.TryGetComponent<Health>(out Health health))
        {
            // Debug.Log(name + " on layer " + LayerMask.LayerToName(gameObject.layer) + " hit " + hit.name);
            health.OnDamage(damage);
            Destroy(gameObject);
        }
        else if( hit.CompareTag("Wall"))
        {
            Destroy(gameObject);
        }
    }
}
