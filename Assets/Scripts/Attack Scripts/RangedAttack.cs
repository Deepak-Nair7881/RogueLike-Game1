using UnityEngine;
using System.Collections;

public class RangedAttack : enemyAttack
{
    [SerializeField] private Bullet bulletprefab;
    private Rigidbody2D rb;

    protected override void Start()
    {
        base.Start();
    }
    protected override IEnumerator PerformAttack()
    {
        Vector2 direction=(player.transform.position - transform.position).normalized;
        Bullet bullet = Instantiate(bulletprefab, transform.position, Quaternion.identity);
        bullet.Launch(direction, 1, false,20f);
    yield break;
    }
}