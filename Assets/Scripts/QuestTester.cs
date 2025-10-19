using UnityEngine;

public class QuestTester : MonoBehaviour
{
    void Start()
    {
        QuestManager.Instance.AddQuest("Factory 1 Quest: Save $10", "Reward: Factory", 10);
        QuestManager.Instance.AddQuest("Factory 2 Quest: Save $25", "Reward: Factory", 25);
        QuestManager.Instance.AddQuest("Barracks Quest: Save $50", "Reward: Barracks", 50);


        InvokeRepeating(nameof(UpdateProgress), 1f, 1f);
    }


    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.I))
        {
            UpdateProgress(10);
        }
    }

    int goblinsDefeated = 0;
    void UpdateProgress(int amount)
    {
        goblinsDefeated++;
        QuestManager.Instance.UpdateQuestProgress("Factory 1 Quest: Save $10", 10);
        QuestManager.Instance.UpdateQuestProgress("Factory 2 Quest: Save $25", 10);
        QuestManager.Instance.UpdateQuestProgress("Barracks Quest: Save $50", 10);



        if (goblinsDefeated >= 50)
            CancelInvoke(nameof(UpdateProgress));
    }
}
