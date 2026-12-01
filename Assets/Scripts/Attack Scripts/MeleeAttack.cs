using UnityEngine;
using System.Collections;
public class MeleeAttack: enemyAttack
{
    protected override IEnumerator PerformAttack()

    {
        Vector2 direction = (player.transform.position - transform.position).normalized;
        Vector2 attackPoint = (Vector2)transform.position + direction * enemyAttackRange;
        if (Physics2D.OverlapCircle(attackPoint, enemyAttackRadius, LayerMask.GetMask("Player")))
        {
            Debug.Log("Enemy hit the player!");
        }
        yield break;
    }
}