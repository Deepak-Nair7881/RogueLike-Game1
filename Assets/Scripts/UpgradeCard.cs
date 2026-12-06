using UnityEngine;
using UnityEngine.UI;
using TMPro;
public class UpgradeCard : MonoBehaviour
{
    [SerializeField]private TMP_Text nameUpgrade;
    [SerializeField]private TMP_Text descriptionUpgrade;
    [SerializeField]private Button upgradeButton;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void Show(Upgrades upgrade,int rank, System.Action<Upgrades> Onpicked)
    {
        nameUpgrade.text=upgrade.name;
        descriptionUpgrade.text=upgrade.desc;
        upgradeButton.onClick.RemoveAllListeners();
        upgradeButton.onClick.AddListener(()=>Onpicked(upgrade));
    }
}
