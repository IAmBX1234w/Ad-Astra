using UnityEngine;

[System.Serializable]
public class Quest
{
    public string questName;
    public string description;
    public string progress;
    public bool isCompleted;

    public int currentProgress;
    public int goalAmount;

    public Quest(string name, string desc, int goal = 1)
    {
        questName = name;
        description = desc;
        isCompleted = false;
        currentProgress = 0;
        goalAmount = goal;
        progress = $"0/{goalAmount}";
    }

    public float GetProgressPercent()
    {
        if (goalAmount == 0) return 1f;
        return Mathf.Clamp01((float)currentProgress / goalAmount);
    }
}
