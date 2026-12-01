using UnityEngine;
public enum StatType{MoveSpeed,AtkPower,HealthBoost,BulletSpeed,RateOfFire}
[CreateAssetMenu(menuName = "Upgrades/UpgradeStat")]
public class UpgradeStat : Upgrades
{
    public StatType stat;
    public float buff;
    public override void Apply(GameObject player)
    {
        PlayerStats stats=player.GetComponent<PlayerStats>();
        switch (stat)
        {
            case StatType.MoveSpeed: 
            stats.movespeed*=buff ; 
            break;
            case StatType.AtkPower: 
            stats.rngdamage+=(int)buff ; 
            break;
            // case StatType.HealthBoost: 
            // stats.+=buff ; 
            // break;
            // case StatType.RateOfFire: 
            // stats.movespeed+=buff ; 
            // break;
            
            
        }
    }
}