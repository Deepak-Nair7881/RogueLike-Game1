using UnityEngine;

public abstract class enemyChase : MonoBehaviour
{
    [SerializeField]protected Transform player;
    [SerializeField] protected float speed=2f;
    [SerializeField] protected Rigidbody2D rb;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    protected virtual void Start()
    {
        rb=GetComponent<Rigidbody2D>();
        player=GameObject.FindGameObjectWithTag("Player").transform;
    }
    void FixedUpdate()
    {
        Vector2 dir=ChaseDirection();
        rb.linearVelocity=dir*speed;
    }
    protected abstract Vector2 ChaseDirection();
}
