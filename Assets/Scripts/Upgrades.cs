using UnityEngine;

[CreateAssetMenu(fileName = "Upgrades", menuName = "Scriptable Objects/Upgrades")]
public abstract class Upgrades : ScriptableObject
{
    public string title;
    [TextArea] public string desc;
    public virtual int maxRank=>1;
    public Sprite Icon;
    public abstract void Apply(GameObject player,int rank);

}
