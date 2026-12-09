using UnityEngine;

namespace AbyssalDays
{
public enum AbilityCategory
{
    Passive,
    AttackSkill
}

public enum AbilityType
{
    None,
    TripleJump,
    GrapplePull,
    // Add future passives or attack skills here:
    // FlashStep,
    // SwordDash,
    // SwordSpite,
    // SwordLunge,
    // SwordBash,
}

[CreateAssetMenu(fileName = "NewAbility", menuName = "AbyssalDays/Ability Data")]
public class AbilityData : ScriptableObject
{
    [Header("Basic Info")]
    public string abilityName;
    [TextArea] public string description;
    public Sprite icon;

    [Header("Classification")]
    public AbilityCategory category;
    public AbilityType abilityType;

    [Header("Optional Stat Values")]
    public int bonusJumps = 1;
    public float damage = 10f;
    public float cooldown = 1f;
}
}