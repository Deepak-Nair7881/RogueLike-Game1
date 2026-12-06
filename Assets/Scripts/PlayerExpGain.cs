using UnityEngine;
public class PlayerExpGain : MonoBehaviour
{
    private PlayerStats stats;
    [SerializeField] private int playerLevel;
    [SerializeField]private int[] xpThresholds={20,40,60,100,160,260,420};
    public event System.Action<int,int> expgainup;
    public event System.Action levelup;
    void Start()
    {
        expgainup?.Invoke(stats.playerxp,xpThresholds[stats.playerlevel - 1]);
    }
    void Awake()
    {
        stats=GetComponent<PlayerStats>();
    }
    void OnEnable()
    {
        XPReward.OnEnemyDeath+=addXP;
    }
    void OnDisable()
    {
        XPReward.OnEnemyDeath-=addXP;
    }
    void addXP(int amount)
    {
        stats.playerxp+=amount;
        if (stats.playerxp >= xpThresholds[stats.playerlevel - 1])
        {
            stats.playerxp-=xpThresholds[stats.playerlevel - 1];
            stats.playerlevel+=1;
            levelup?.Invoke();
            Debug.Log(stats.playerlevel);
        }
        expgainup?.Invoke(stats.playerxp,xpThresholds[stats.playerlevel - 1]);
    }
}