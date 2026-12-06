using UnityEngine;
using UnityEngine.UI;
public class Health : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [SerializeField] private int maxHealth;
    private int currentHealth;
    private bool status=true;
    public event System.Action<int,int> OnDamagetaken;
    public event System.Action OnDied;
    void Start()
    {
        currentHealth = maxHealth;
        OnDamagetaken?.Invoke(currentHealth,maxHealth);

    }

    // Update is called once per frame
    public void IncreaseHealth(int amount)
    {
        maxHealth += amount;
        currentHealth += amount;
        OnDamagetaken?.Invoke(currentHealth,maxHealth);
    }
    public void OnDamage(int damage)
    {
        currentHealth -= damage;
        if(currentHealth <= 0)
        {
            status = false;
            OnDied?.Invoke();
            Destroy(gameObject);
        }
        OnDamagetaken?.Invoke(currentHealth,maxHealth);
    }
}
