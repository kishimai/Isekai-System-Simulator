using UnityEngine;

[System.Serializable]
public class Skill
{
    public string skillId;
    public string name;
    public string description;
    public int manaCost;
    public int baseDamage;
    public float statScaling; // e.g. STR * 1.2

    public int CalculateDamage(PlayerStats stats)
    {
        return baseDamage + Mathf.RoundToInt(stats.strength * statScaling);
    }
}
