using System.Collections.Generic;
using UnityEngine;

public class TalentManager : MonoBehaviour
{
    public static TalentManager Instance;

    [Header("All Talents")]
    public List<TalentData> allTalents = new List<TalentData>();

    [Header("Points")]
    public int availablePoints = 3;

    private HashSet<TalentData> learnedTalents = new HashSet<TalentData>();
    private PlayerStats playerStats;

    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
        {
            Destroy(gameObject);
            return;
        }

        playerStats = GetComponent<PlayerStats>();
    }

    private void Start()
    {
        RefreshLearnedTalents();
    }

    public bool CanLearn(TalentData talent)
    {
        if (talent == null)
            return false;

        if (learnedTalents.Contains(talent))
            return false;

        if (availablePoints < talent.talentPointCost)
            return false;

        if (talent.prerequisites != null)
        {
            foreach (TalentData prereq in talent.prerequisites)
            {
                if (prereq != null && !learnedTalents.Contains(prereq))
                    return false;
            }
        }

        return true;
    }

    public void LearnTalent(TalentData talent)
    {
        if (!CanLearn(talent))
            return;

        learnedTalents.Add(talent);
        availablePoints -= talent.talentPointCost;
        ApplyTalent(talent);

        Debug.Log("Learned talent: " + talent.displayName);
        SaveProgress();
    }

    private void ApplyTalent(TalentData talent)
    {
        if (talent.modifiers == null)
            return;

        foreach (TalentModifier mod in talent.modifiers)
        {
            playerStats.AddModifier(mod.statName, mod.value);
        }
    }

    public bool IsLearned(TalentData talent)
    {
        return learnedTalents.Contains(talent);
    }

    public void RefreshLearnedTalents()
    {
        // если позже будет загрузка сохранения
        foreach (TalentData talent in learnedTalents)
        {
            ApplyTalent(talent);
        }
    }

    public void SaveProgress()
    {
        PlayerPrefs.SetInt("TalentPoints", availablePoints);

        List<string> learnedNames = new List<string>();
        foreach (TalentData talent in learnedTalents)
        {
            learnedNames.Add(talent.name);
        }

        string joined = string.Join("|", learnedNames);
        PlayerPrefs.SetString("LearnedTalents", joined);
        PlayerPrefs.Save();
    }

    public void LoadProgress()
    {
        availablePoints = PlayerPrefs.GetInt("TalentPoints", 3);
        learnedTalents.Clear();

        string joined = PlayerPrefs.GetString("LearnedTalents", "");
        if (string.IsNullOrEmpty(joined))
            return;

        string[] names = joined.Split('|');

        foreach (string talentName in names)
        {
            TalentData talent = allTalents.Find(t => t.name == talentName);
            if (talent != null)
            {
                learnedTalents.Add(talent);
            }
        }

        ReapplyAllTalents();
    }

    private void ReapplyAllTalents()
    {
        // Полного сброса модификаторов здесь нет,
        // поэтому лучше вызывать LoadProgress только при старте сцены.
        foreach (TalentData talent in learnedTalents)
        {
            ApplyTalent(talent);
        }
    }
}