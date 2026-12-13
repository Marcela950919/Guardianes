using UnityEngine;
using TMPro;

/// <summary>
/// Manages the timed wood collection minigame for the Artisan NPC.
/// Awards a New Year effigy piece via GameManager upon completion.
/// </summary>
public class ArtisanQuest : MonoBehaviour
{
    public static ArtisanQuest instance;

    [Header("Quest Settings")]
    public float timeLimit = 30f;
    public int targetLogs = 3;
    public GameObject[] woodLogs;

    [Header("UI & Accessibility (WCAG)")]
    public GameObject questPanel;
    public TMP_Text timerText;
    public TMP_Text logCounterText;
    public TMP_Text subtitleText;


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
        SetLogsActive(false);
    }

    private void Update()
    {
        if (!isQuestActive) return;

        currentTime -= Time.deltaTime;
        if (timerText != null)
        {
            timerText.text = "Time: " + Mathf.CeilToInt(currentTime) + "s";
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
        UpdateLogUI();
        SetLogsActive(true);
        ShowSubtitle("[Quest started: Collect 3 logs before time runs out]");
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

        ShowSubtitle("[Wood log collected: " + collectedLogs + " / " + targetLogs + "]");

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

        // Mensaje al recibir la pieza del artesano
        ShowSubtitle("[¡Recibiste aserrín para tu Año Viejo!]");

        // Connect with main GameManager to award 1 piece of the Año Viejo
        if (GameManager.instance != null)
        {
            GameManager.instance.CollectPiece();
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