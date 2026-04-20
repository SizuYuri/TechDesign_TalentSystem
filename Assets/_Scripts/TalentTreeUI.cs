using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class TalentTreeUI : MonoBehaviour
{
    [Header("UI References")]
    public GameObject talentPanel;
    public Transform talentContainer;
    public GameObject talentNodePrefab;
    public TalentManager talentManager;
    public Text pointsText;

    private bool isOpen = false;
    private Dictionary<TalentData, GameObject> nodeMap = new Dictionary<TalentData, GameObject>();

    private void Start()
    {
        talentPanel.SetActive(false);
        BuildTree();
        RefreshUI();
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.K))
        {
            isOpen = !isOpen;
            talentPanel.SetActive(isOpen);

            if (isOpen)
                RefreshUI();
        }
    }

    private void BuildTree()
    {
        foreach (Transform child in talentContainer)
        {
            Destroy(child.gameObject);
        }

        nodeMap.Clear();

        foreach (TalentData talent in talentManager.allTalents)
        {
            GameObject node = Instantiate(talentNodePrefab, talentContainer);
            nodeMap[talent] = node;

            Transform iconTransform = node.transform.Find("Icon");
            Transform nameTransform = node.transform.Find("Name");
            Transform descTransform = node.transform.Find("Description");
            Transform costTransform = node.transform.Find("Cost");

            if (iconTransform != null)
                iconTransform.GetComponent<Image>().sprite = talent.icon;

            if (nameTransform != null)
                nameTransform.GetComponent<Text>().text = talent.displayName;

            if (descTransform != null)
                descTransform.GetComponent<Text>().text = talent.description;

            if (costTransform != null)
                costTransform.GetComponent<Text>().text = "Cost: " + talent.talentPointCost;

            Button btn = node.GetComponent<Button>();
            TalentData capturedTalent = talent;
            btn.onClick.AddListener(() => TryLearn(capturedTalent));
        }
    }

    private void TryLearn(TalentData talent)
    {
        talentManager.LearnTalent(talent);
        RefreshUI();
    }

    private void RefreshUI()
    {
        if (pointsText != null)
            pointsText.text = "Talent Points: " + talentManager.availablePoints;

        foreach (KeyValuePair<TalentData, GameObject> pair in nodeMap)
        {
            TalentData talent = pair.Key;
            GameObject node = pair.Value;

            bool learned = talentManager.IsLearned(talent);
            bool canLearn = talentManager.CanLearn(talent);

            Button btn = node.GetComponent<Button>();
            Image bg = node.GetComponent<Image>();

            if (btn != null)
                btn.interactable = !learned && canLearn;

            if (bg != null)
            {
                if (learned)
                    bg.color = Color.green;
                else if (canLearn)
                    bg.color = Color.white;
                else
                    bg.color = Color.gray;
            }
        }
    }
}