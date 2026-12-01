using System.Data;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UI;

public class XPBar : MonoBehaviour
{
    [SerializeField]private PlayerExpGain expgain;
    [SerializeField]private Image fill;
    void OnEnable()
    {
        expgain.expgainup+=UpdateXpbar;
    }
    void OnDisable()
    {
        if (expgain != null)
        {
            expgain.expgainup-=UpdateXpbar;
        }
    }
    void UpdateXpbar(int current,int max)
    {
        fill.fillAmount=(float)current/max;
    }
}
