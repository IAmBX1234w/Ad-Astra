using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class EnergyManager : MonoBehaviour
{
    public static EnergyManager Instance;

    [Header("Energy Settings")]
    public int maxEnergy = 100;
    public int currentEnergy;
    public float drainInterval = 1f; // seconds between each drain
    public bool isRunning = true;

    [Header("UI (optional)")]
    public Text energyText; // optional text display

    private float timer;

    private void Awake()
    {
        Instance = this;
    }
    void Start()
    {
        currentEnergy = maxEnergy;
        UpdateUI();
    }

    void Update()
    {
        if (!isRunning) return;

        timer += Time.deltaTime;
        if (timer >= drainInterval)
        {
            timer = 0f;
            DrainEnergy(10);
        }
    }

    public void DrainEnergy(int amount)
    {
        currentEnergy = Mathf.Max(0, currentEnergy - amount);
        UpdateUI();

        if (currentEnergy <= 0)
        {
            isRunning = false;
            OnEnergyDepleted();
        }
    }

    public void AddEnergy(int amount)
    {
        currentEnergy = Mathf.Min(maxEnergy, currentEnergy + amount);
        UpdateUI();
    }

    private void UpdateUI()
    {
        if (energyText != null)
            energyText.text = $"{currentEnergy}/{maxEnergy}";
    }

    private void OnEnergyDepleted()
    {
        Debug.Log("Energy depleted! Ship has no power!");
        // You can trigger a game-over, disable controls, etc.
    }
}
