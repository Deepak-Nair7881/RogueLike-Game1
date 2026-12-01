using System.Dynamic;
using UnityEngine;
public class XPReward : MonoBehaviour
{
    public static event System.Action<int> OnEnemyDeath;
    [SerializeField] public int xp=5;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        GetComponent<Health>().OnDied+=GiveXp;
    }

    // Update is called once per frame
    void GiveXp()
    {
        OnEnemyDeath?.Invoke(xp);
    }
}
