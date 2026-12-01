using UnityEngine;
using System.Collections;
public abstract class enemyAttack : MonoBehaviour
{
    protected GameObject player;
    [SerializeField]protected float enemyAttackRange = 1f;
    [SerializeField]protected float enemyAttackRadius = 0.5f;
    private bool isAttacking = false;
    public bool IsAttacking => isAttacking;
    private bool isPlayerInRange=false;
    [SerializeField]protected float CooldownTime = 3f;
    private float nextAttackTime = 0f;
    [SerializeField]protected float windUpTime=0.5f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    protected virtual void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player");
    }
    IEnumerator Attack()
    {
        isAttacking = true;
        yield return new WaitForSeconds(windUpTime);
        yield return StartCoroutine(PerformAttack());
        nextAttackTime = Time.time + CooldownTime;
        isAttacking = false;
    }
    // Update is called once per frame
    void Update()
    {
        if(Vector2.Distance(transform.position, player.transform.position) <= enemyAttackRange)
        {
            isPlayerInRange = true;
        }
        else
        {
            isPlayerInRange = false;
        }
        if(isPlayerInRange && !isAttacking && Time.time >= nextAttackTime)
        {
            StartCoroutine(Attack());
        }

    }
    protected abstract IEnumerator PerformAttack();
}
