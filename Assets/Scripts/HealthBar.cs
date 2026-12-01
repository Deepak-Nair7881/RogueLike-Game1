using System.Data;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UI;
public class HealthBar : MonoBehaviour
{
    [SerializeField]private Health health;
    [SerializeField]private Image fill;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void OnEnable()
    {
        health.OnDamagetaken+=UpdateBar;
    }
    void OnDisable()
    {
        if (health != null)
        {
            health.OnDamagetaken-=UpdateBar;
        }
    }

    // Update is called once per frame
    void UpdateBar(int current,int max)
    {
        fill.fillAmount=(float)current/max;
    }
}
