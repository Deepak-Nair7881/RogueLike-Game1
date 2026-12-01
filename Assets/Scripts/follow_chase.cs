using UnityEngine;
using System.Collections;
public class follow_chase : enemyChase
{
    protected override Vector2 ChaseDirection()
    {
        return ((Vector2)(player.position-transform.position)).normalized;
    }
}