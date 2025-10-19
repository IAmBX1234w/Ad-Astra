using System.Collections;
using System.Text;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public GameData gameData;
    public GameObject newPlanetPanel;
    public GameObject loadingPanel;

    public ExampleShipControl player;

    private string reactApiUrl = "https://fetch-game-data-3rl6eg2iaq-uc.a.run.app"; // Change to your API endpoint
    private string reactPostUrl = "https://store-game-data-3rl6eg2iaq-uc.a.run.app"; // POST endpoint



    private void Awake()
    {
        // Make this persist between scenes
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
        newPlanetPanel.SetActive(false);
        //loadingPanel.SetActive(true);

        //StartCoroutine(FetchGameDataFromReact());

    }

    private void Update()
    {

    }

    public void StartGame()
    {
        loadingPanel.SetActive(false);
        player.isPaused = false;
    }

    /// <summary>
    /// Fetches data from React backend and starts the game once data is received.
    /// </summary>
    private IEnumerator FetchGameDataFromReact()
    {
        using (UnityWebRequest www = UnityWebRequest.Get(reactApiUrl))
        {
            yield return www.SendWebRequest();

            if (www.result != UnityWebRequest.Result.Success)
            {
                Debug.LogError("Failed to fetch data from React: " + www.error);
                // Optionally retry or show error UI
            }
            else
            {
                // Successfully received JSON data
                string jsonData = www.downloadHandler.text;
                Debug.Log("Received data from React: " + jsonData);

                gameData = JsonUtility.FromJson<GameData>(jsonData);
                QuestManager.Instance.AddQuest("Factory Quest 1", "Reward: Factory", gameData.goal1);
                QuestManager.Instance.AddQuest("Factory Quest 2", "Reward: Factory", gameData.goal2);
                QuestManager.Instance.AddQuest("Barracks Quest", "Reward: Barracks", gameData.goal3);


                EnergyManager.Instance.currentEnergy = gameData.energy;
                TroopManager.Instance.troopCount = gameData.troopCount;
                //TroopManager.Instance.Intialize();
                QuestManager.Instance.factory1.gameObject.SetActive(gameData.factory1);
                QuestManager.Instance.factory2.gameObject.SetActive(gameData.factory2);
                QuestManager.Instance.barracks.gameObject.SetActive(gameData.barracks);

                // Start the game after data is ready
                StartGame();
            }
        }
    }

    // <summary>
    /// Sends full GameData object to React as JSON.
    /// </summary>
    public void SendGameDataToReact(GameData data)
    {
        string json = JsonUtility.ToJson(data);
        StartCoroutine(PostJsonCoroutine(json));
    }

    private IEnumerator PostJsonCoroutine(string jsonString)
    {
        UnityWebRequest www = new UnityWebRequest(reactPostUrl, "POST");
        byte[] bodyRaw = Encoding.UTF8.GetBytes(jsonString);
        www.uploadHandler = new UploadHandlerRaw(bodyRaw);
        www.downloadHandler = new DownloadHandlerBuffer();
        www.SetRequestHeader("Content-Type", "application/json");

        yield return www.SendWebRequest();

        if (www.result != UnityWebRequest.Result.Success)
        {
            Debug.LogError("Failed to send GameData: " + www.error);
        }
        else
        {
            Debug.Log("GameData sent successfully: " + www.downloadHandler.text);
        }
    }


    /// <summary>
    /// Loads a scene by name.
    /// </summary>
    public void LoadScene(string sceneName)
    {
        SceneManager.LoadScene(sceneName);
    }

    /// <summary>
    /// Loads a scene by index (from Build Settings).
    /// </summary>
    public void LoadScene(int sceneIndex)
    {
        SceneManager.LoadScene(sceneIndex);
    }

    /// <summary>
    /// Reloads the current active scene.
    /// </summary>
    public void ReloadScene()
    {
        Scene activeScene = SceneManager.GetActiveScene();
        SceneManager.LoadScene(activeScene.name);
    }

    /// <summary>
    /// Quits the game (works in build only).
    /// </summary>
    public void QuitGame()
    {
        GameData data = new GameData
        {
            factory1 = QuestManager.Instance.factory1.isActiveAndEnabled,
            factory2 = QuestManager.Instance.factory2.isActiveAndEnabled,
            barracks = QuestManager.Instance.barracks.isActiveAndEnabled,
            troopCount = TroopManager.Instance.troopCount,
            energy = EnergyManager.Instance.currentEnergy
        };

        GameManager.Instance.SendGameDataToReact(data);


        Debug.Log("Quitting game...");
        Application.Quit();
    }

    public void toggleNewPlanetPanel()
    {
        newPlanetPanel.SetActive(!newPlanetPanel.activeSelf);
    }
}
