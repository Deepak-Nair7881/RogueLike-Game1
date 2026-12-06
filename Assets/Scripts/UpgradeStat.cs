using UnityEngine;
public enum StatType{MoveSpeed,AtkPower,HealthBoost,BulletSpeed,RateOfFire}
[CreateAssetMenu(menuName = "Upgrades/UpgradeStat")]
public class UpgradeStat : Upgrades
{
    public StatType stat;
    public float[] bufflevels={1.05f,1.25f,1.5f,1.75f,2.0f};
    public override int maxRank=>bufflevels.Length;
    public override void Apply(GameObject player,int rank)
    {
        PlayerStats stats=player.GetComponent<PlayerStats>();
        switch (stat)
        {
            case StatType.MoveSpeed: 
            stats.movespeed*=bufflevels[rank]; 
            break;
            case StatType.AtkPower: 
            stats.rngdamage+=(int)bufflevels[rank]; 
            break;
            case StatType.HealthBoost: 
            player.GetComponent<Health>().IncreaseHealth((int)bufflevels[rank]);
            break;
            case StatType.RateOfFire: 
            stats.fireCooldown-=bufflevels[rank]; ; 
            break;
        }
    }
}