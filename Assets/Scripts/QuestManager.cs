using System.Collections.Generic;
using UnityEngine;

public class QuestManager : MonoBehaviour
{
    public static QuestManager Instance;
    public QuestListUI questListUI;
    public Factory factory1;
    public Factory factory2;
    public Barracks barracks;


    private List<Quest> activeQuests = new List<Quest>();

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);

        questListUI.gameObject.SetActive(false);
        factory1.gameObject.SetActive(false);
        factory2.gameObject.SetActive(false);
        barracks.gameObject.SetActive(false);
    }

    public void AddQuest(string name, string desc, int goal = 1)
    {
        Quest newQuest = new Quest(name, desc, goal);
        activeQuests.Add(newQuest);
        questListUI.AddQuestUI(newQuest);
    }

    public void UpdateQuestProgress(string name, int amount = 1)
    {
        Quest quest = activeQuests.Find(q => q.questName == name);
        if (quest != null && !quest.isCompleted)
        {
            quest.currentProgress += amount;
            if (quest.currentProgress >= quest.goalAmount)
            {
                quest.currentProgress = quest.goalAmount;
                quest.isCompleted = true;
                if (quest.isCompleted && quest.questName == "Factory 1 Quest: Save $10")
                {
                    factory1.gameObject.SetActive(true);
                }
                if (quest.isCompleted && quest.questName == "Factory 2 Quest: Save $25")
                {
                    factory2.gameObject.SetActive(true);
                }
                if (quest.isCompleted && quest.questName == "Barracks Quest: Save $50")
                {
                    barracks.gameObject.SetActive(true);
                }
            }
            quest.progress = $"{quest.currentProgress}/{quest.goalAmount}";
            questListUI.UpdateQuestUI(quest);
        }
    }

    public void RemoveQuest(string name)
    {
        Quest quest = activeQuests.Find(q => q.questName == name);
        if (quest != null)
        {
            activeQuests.Remove(quest);
            questListUI.RemoveQuestUI(name);
        }
    }

    public void ToggleQuest()
    {
        questListUI.gameObject.SetActive(!questListUI.gameObject.activeSelf);
    }

    public void Intialize()
    {

    }

    public List<Quest> GetActiveQuests() => activeQuests;
}
