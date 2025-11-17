using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class SkillList { public List<Skill> skills; }

public class SkillDatabase : MonoBehaviour
{
    public string resourcePath = "skills";
    public List<Skill> skills;

    void Awake() => Load();

    public void Load()
    {
        var txt = Resources.Load<TextAsset>(resourcePath);
        if (txt == null) { skills = new List<Skill>(); return; }
        var list = JsonUtility.FromJson<SkillList>(txt.text);
        skills = list?.skills ?? new List<Skill>();
    }

    // changed to match Skill.skillId field name
    public Skill GetSkillById(string id) => skills.Find(s => s.skillId == id);
}
