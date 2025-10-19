using UnityEngine;
using UnityEngine.UI;

public class QuestItemUI : MonoBehaviour
{
    public GameObject checkImage; // assign the Check child in Inspector

    // Toggle the check image on/off
    public void SetCompleted(bool isCompleted)
    {
        checkImage.SetActive(isCompleted);
    }
}
