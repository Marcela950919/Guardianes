using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// Manages the timed wood collection minigame for the Artisan NPC.
/// Displays the completion reward panel and returns to the main map scene.
/// </summary>
public class ArtisanQuest : MonoBehaviour
{
    public static ArtisanQuest instance;

    [Header("Quest Settings")]
    public float timeLimit = 30f;
    public int targetLogs = 3;
    public GameObject[] woodLogs;

    [Header("Quest UI & Accessibility (WCAG)")]
    public GameObject questPanel;
    public TMP_Text timerText;
    public TMP_Text logCounterText;
    public TMP_Text subtitleText;

    [Header("Completion Reward UI")]
    public GameObject rewardPanel;
    public TMP_Text rewardMessageText;
    public Button returnToMapButton;

    [Header("Map Scene Transition")]
    public string mapSceneName = "MapScene";
    public string pieceId = "Piece_Sawdust";

    [Header("Audio")]
    public AudioSource audioSource;
    public AudioClip logCollectSFX;
    public AudioClip questCompleteSFX;
    public AudioClip questFailSFX;

    private float currentTime;
    private int collectedLogs = 0;
    private bool isQuestActive = false;
    private bool isQuestCompleted = false;

    private void Awake()
    {
        if (instance == null) instance = this;
    }

    private void Start()
    {
        if (questPanel != null) questPanel.SetActive(false);
        if (rewardPanel != null) rewardPanel.SetActive(false);

        if (returnToMapButton != null)
        {
            returnToMapButton.onClick.AddListener(ReturnToMap);
        }

        SetLogsActive(false);
    }

    private void Update()
    {
        if (!isQuestActive) return;

        currentTime -= Time.deltaTime;
        if (timerText != null)
        {
            timerText.text = "Tiempo: " + Mathf.CeilToInt(currentTime) + "s";
        }

        if (currentTime <= 0f)
        {
            FailQuest();
        }
    }

    /// <summary>
    /// Starts or restarts the timed wood collection mission.
    /// </summary>
    public void StartQuest()
    {
        if (isQuestCompleted || isQuestActive) return;

        collectedLogs = 0;
        currentTime = timeLimit;
        isQuestActive = true;

        if (questPanel != null) questPanel.SetActive(true);
        if (rewardPanel != null) rewardPanel.SetActive(false);

        UpdateLogUI();
        SetLogsActive(true);
        ShowSubtitle("[Quest started: Collect " + targetLogs + " logs before time runs out]");
    }

    /// <summary>
    /// Called by WoodLogCollectible when the player touches a log.
    /// </summary>
    public void CollectLog()
    {
        if (!isQuestActive) return;

        collectedLogs++;
        UpdateLogUI();

        if (audioSource != null && logCollectSFX != null)
        {
            audioSource.PlayOneShot(logCollectSFX);
        }

        ShowSubtitle("[Troncos collected: " + collectedLogs + " / " + targetLogs + "]");

        if (collectedLogs >= targetLogs)
        {
            CompleteQuest();
        }
    }

    private void CompleteQuest()
    {
        isQuestActive = false;
        isQuestCompleted = true;

        if (questPanel != null) questPanel.SetActive(false);
        if (audioSource != null && questCompleteSFX != null)
        {
            audioSource.PlayOneShot(questCompleteSFX);
        }

        ShowSubtitle("[You received sawdust for your Año Viejo!]");

        // Show completion panel and button to return to the map
        if (rewardPanel != null)
        {
            rewardPanel.SetActive(true);
        }

        if (rewardMessageText != null)
        {
            rewardMessageText.text = "Congratulations! You collected all " + targetLogs + " logs and obtained Sawdust for your Año Viejo.";
        }
    }

    private void FailQuest()
    {
        isQuestActive = false;
        SetLogsActive(false);

        if (questPanel != null) questPanel.SetActive(false);
        if (audioSource != null && questFailSFX != null)
        {
            audioSource.PlayOneShot(questFailSFX);
        }

        ShowSubtitle("[Time is up! Talk to the Artisan to try again]");
    }

    /// <summary>
    /// Called by the Return to Map button on the reward panel.
    /// </summary>
    public void ReturnToMap()
    {
        if (GameProgressManager.Instance != null)
        {
            GameProgressManager.Instance.CollectPiece(pieceId);
        }

        if (!string.IsNullOrEmpty(mapSceneName))
        {
            SceneManager.LoadScene(mapSceneName);
        }
        else
        {
            Debug.LogWarning("Map Scene Name is empty in ArtisanQuest.");
        }
    }

    private void UpdateLogUI()
    {
        if (logCounterText != null)
        {
            logCounterText.text = "Wood Logs: " + collectedLogs + " / " + targetLogs;
        }
    }

    private void SetLogsActive(bool state)
    {
        if (woodLogs == null) return;
        foreach (GameObject log in woodLogs)
        {
            if (log != null) log.SetActive(state);
        }
    }

    private void ShowSubtitle(string message)
    {
        if (subtitleText != null)
        {
            subtitleText.text = message;
        }
    }
}