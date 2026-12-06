using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using System.Collections.Generic;
using UnityEngine.UIElements;
public class levelUpmanager : MonoBehaviour
{
    [SerializeField]private PlayerStats playerStats;
    [SerializeField]private GameObject player;
    [SerializeField]private Dictionary<Upgrades, int> ranks=new Dictionary<Upgrades, int>();
    [SerializeField]private PlayerExpGain playerExpGain;
    [SerializeField]private UpgradeStat[] upgradeStats;
    [SerializeField]private UpgradeCard[] upgradeCards;
    [SerializeField]private PlayerInput playerInput;
    [SerializeField]private GameObject panel;
    int GetRank(Upgrades u)
    {
        if(ranks.TryGetValue(u,out int rank)){
        return rank;
        }
        else
        {
            return 0;
        }
    }
    List<Upgrades> GetUpgrades(int count)
    {
        List<Upgrades>total=new List<Upgrades>();
        foreach(Upgrades u in upgradeStats)
        {
            if (GetRank(u) < u.maxRank)
            {
                total.Add(u);
            }
        }
        for(int i = total.Count - 1; i > 0; i--)
        {
            int j=Random.Range(0,i+1);
            (total[i],total[j])=(total[j],total[i]);
        }
        return total.GetRange(0,Mathf.Min(count,total.Count));
    }
    void OnEnable()
    {
        playerExpGain.levelup += OnLevelUp;
    }
    void OnDisable()
    {
        if(playerExpGain!=null)playerExpGain.levelup -= OnLevelUp;
    }
    void OnLevelUp()
    {
        panel.SetActive(true);
        playerInput.enabled = false;
        Time.timeScale = 0f;
        List<Upgrades> upgrades = GetUpgrades(upgradeCards.Length);
        for(int i = 0; i < upgradeCards.Length; i++)
        {
            bool ifchoice=i<upgrades.Count;
            upgradeCards[i].gameObject.SetActive(ifchoice);
            if (ifchoice)
            {
                upgradeCards[i].Show(upgrades[i], GetRank(upgrades[i]), choose);
            }
        }
        

    }
    void choose(Upgrades upgrade)
    {
        
    }
}