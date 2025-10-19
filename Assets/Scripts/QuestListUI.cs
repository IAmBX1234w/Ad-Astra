using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System.Collections.Generic;
using static UnityEngine.EventSystems.EventTrigger;

public class QuestListUI : MonoBehaviour
{
    [Header("UI References")]
    public Text questTitleText;
    public Transform questListParent;
    public GameObject questItemPrefab;

    private Dictionary<string, GameObject> questUIEntries = new Dictionary<string, GameObject>();
    private void Start()
    {
        questTitleText.text = "Active Quests";
    }

    public void AddQuestUI(Quest quest)
    {
        GameObject newItem = Instantiate(questItemPrefab, questListParent);
        var texts = newItem.GetComponentsInChildren<Text>();
        Slider progressBar = newItem.GetComponentInChildren<Slider>();

        texts[0].text = quest.questName;
        texts[1].text = quest.description;
        texts[2].text = quest.progress;
        progressBar.value = quest.GetProgressPercent();
        QuestItemUI itemUI = newItem.GetComponent<QuestItemUI>();
        if (itemUI != null)
        {
            itemUI.SetCompleted(quest.isCompleted);
        }

        questUIEntries[quest.questName] = newItem;
    }

    public void UpdateQuestUI(Quest quest)
    {
        if (questUIEntries.TryGetValue(quest.questName, out GameObject entry))
        {
            var texts = entry.GetComponentsInChildren<Text>();
            Slider progressBar = entry.GetComponentInChildren<Slider>();
            texts[2].text = quest.progress;

            progressBar.value = quest.GetProgressPercent();

            if (quest.isCompleted)
            {
                QuestItemUI itemUI = entry.GetComponent<QuestItemUI>();
                if (itemUI != null)
                {
                    itemUI.SetCompleted(quest.isCompleted);
                }
            }
        }
    }

    public void RemoveQuestUI(string questName)
    {
        if (questUIEntries.TryGetValue(questName, out GameObject entry))
        {
            Destroy(entry);
            questUIEntries.Remove(questName);
        }
    }
}
