using UnityEngine;

[System.Serializable]
public class TalentModifier
{
    public string statName;   // Health, Mana, Damage, Speed
    public float value;
}

[CreateAssetMenu(fileName = "Talent", menuName = "Talents/TalentData")]
public class TalentData : ScriptableObject
{
    public string displayName;
    public Sprite icon;

    [TextArea(2, 4)]
    public string description;

    public TalentModifier[] modifiers;
    public TalentData[] prerequisites;
    public int talentPointCost = 1;
}