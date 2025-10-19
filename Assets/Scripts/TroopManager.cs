using UnityEngine;

public class TroopManager : MonoBehaviour
{

    public static TroopManager Instance; // Singleton instance

    public GameObject troopPrefab;     // Prefab of the troop sprite
    public Transform spawnPoint;       // Where the troop appears
    public Transform target;           // The sprite the troop follows
    public int troopEnergyCost = 100;   // Energy cost to summon
    public int troopCount = 0;        // Number of troops summoned

    private bool flip = false;


    private void Awake()
    {
        // Implement singleton pattern
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject); // Optional: persist across scenes
        }
        else
        {
            Destroy(gameObject);
        }
    }
    private void Start()
    {
    }

    public void SummonTroop()
    {
        // Check if enough energy
        if (EnergyManager.Instance.currentEnergy >= troopEnergyCost)
        {
            // Subtract energy
            EnergyManager.Instance.DrainEnergy(troopEnergyCost);


            // Determine direction behind the target
            Vector3 offset = flip ? target.right * 10f : -target.right * 10f; // 1.5 units behind (adjust as needed)
            Vector3 spawnPos = target.position + offset;

            // Spawn troop
            GameObject troopObj = Instantiate(troopPrefab, spawnPos, Quaternion.identity);
            Troop troop = troopObj.GetComponent<Troop>();

            troopCount++;
            if (troopCount == 3)
            {
                GameManager.Instance.toggleNewPlanetPanel();
            }

            // Assign target
            troop.target = target;
        }
        else
        {
            Debug.Log("Not enough energy to summon troop!");
        }
    }

    //public void Intialize()
    //{
    //    int temp = troopCount; 
    //    for (int i = 0; i < temp; i++)
    //    {
    //        SummonTroop();
    //    }
    //}
}
