using UnityEngine;
using Cysharp.Threading.Tasks;

public enum skillType
{
    Power,
    Technique,
    Speed,
}

[CreateAssetMenu(menuName = "Battle/Skill")]
public class SkillData : ScriptableObject
{
    public skillType type;
    public string skillName;
    public int damage;

    public SkillEffect[] effects;
}

public abstract class SkillEffect : ScriptableObject
{
    public abstract UniTask Execute(BattleCharacter target);
}