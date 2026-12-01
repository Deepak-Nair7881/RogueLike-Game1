using UnityEngine;
using System.Collections;
public class surround_chase : enemyChase
{
    protected float minDistance=3f;
    protected float maxDistance=7f;
    [SerializeField]private LayerMask  wall;
    [SerializeField]private float raydist=1f;

    bool isBlocked(Vector2 dir)
    {
        if (Physics2D.CircleCast(transform.position,0.45f, dir,raydist,wall))
        {
            return true;
            
        }
        else
        {
            return false;
        }
    }
    protected override Vector2 ChaseDirection()
    {
        if (Vector2.Distance(player.position, transform.position) > maxDistance)
        {
            return((Vector2)(player.position-transform.position)).normalized;
        }
        if(Vector2.Distance(player.position, transform.position) < minDistance)
        {
            Vector2 dist=((Vector2)(player.position-transform.position)).normalized;
            Vector2 away=-1*dist;
            Vector2 side1=Vector2.Perpendicular(dist);
            Vector2 side2=-1*side1;
            if(!isBlocked(away))return away;
            if(!isBlocked(side1))return side1;
            if(!isBlocked(side2))return side2;
            else return Vector2.zero;
        }
        return Vector2.zero;
    }
}