using UnityEngine;

[System.Serializable]
public class PlayerStats
{
    public int level = 1;
    public int exp = 0;
    public int maxHP = 100;
    public int hp = 100;
    public int maxMP = 40;
    public int mp = 40;

    public int strength = 10;
    public int agility = 8;
    public int vitality = 10;
    public int intelligence = 6;
    public int perception = 7;

    public int expToNext => 100 + (level - 1) * 50;

    public void GainExp(int amount)
    {
        exp += amount;
        while (exp >= expToNext)
        {
            exp -= expToNext;
            LevelUp();
        }
    }

    void LevelUp()
    {
        level++;
        maxHP += 10;
        maxMP += 4;
        strength += 2;
        agility += 1;
        vitality += 2;
        intelligence += 1;
        perception += 1;
        hp = maxHP;
        mp = maxMP;
    }

    public void TakeDamage(int d) { hp -= d; if (hp < 0) hp = 0; }
    public void Heal(int amount) { hp = Mathf.Min(maxHP, hp + amount); }
    public bool IsDead => hp <= 0;
}
