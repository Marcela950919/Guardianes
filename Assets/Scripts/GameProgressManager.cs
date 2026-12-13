using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// Persistent progress manager across all scenes:
/// - Displays a global progress counter (e.g., 0/2, 1/2, 2/2).
/// - Shows the completion panel with message, image, and restart button
///   when reaching the required pieces and returning to the map.
/// </summary>
public class GameProgressManager : MonoBehaviour
{
    public static GameProgressManager Instance;

    [Header("Progress Settings")]
    public string mapSceneName = "MapScene";
    public int totalPiecesRequired = 2;

    [Header("Global Counter UI (Visible in All Scenes)")]
    public TMP_Text progressText;
    public string progressPrefix = "Puntos: ";

    [Header("Completion UI (Shown on Map When Completed)")]
    public GameObject completionPanel;
    public TMP_Text completionText;
    public Image completionImage;
    public Button restartButton;

    [TextArea]
    public string finalMessage = "¡Felicitaciones! Has armado tu Año Viejo.";

    private readonly HashSet<string> collectedPieces = new HashSet<string>();
    private bool completionShown = false;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);

            // Keep the parent Canvas alive across scenes if this script is inside a Canvas
            Transform rootTransform = transform.root;
            if (rootTransform != null && rootTransform != transform)
            {
                DontDestroyOnLoad(rootTransform.gameObject);
            }

            SceneManager.sceneLoaded += OnSceneLoaded;
        }
        else if (Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        if (restartButton != null)
        {
            restartButton.onClick.RemoveAllListeners();
            restartButton.onClick.AddListener(RestartProgress);
        }

        UpdateProgressUI();
        HideCompletionUI();
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
        }
    }

    /// <summary>
    /// Registers a completed piece ID once and updates the global counter.
    /// </summary>
    public void CollectPiece(string pieceId)
    {
        if (string.IsNullOrWhiteSpace(pieceId)) return;

        if (collectedPieces.Add(pieceId))
        {
            Debug.Log("Piece collected: " + pieceId + " (" + collectedPieces.Count + "/" + totalPiecesRequired + ")");
            UpdateProgressUI();
        }
    }

    public int GetCollectedCount()
    {
        return collectedPieces.Count;
    }

    public bool HasPiece(string pieceId)
    {
        return !string.IsNullOrWhiteSpace(pieceId) && collectedPieces.Contains(pieceId);
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        UpdateProgressUI();

        bool isMapScene = string.IsNullOrEmpty(mapSceneName) || scene.name == mapSceneName;

        if (isMapScene && collectedPieces.Count >= totalPiecesRequired && !completionShown)
        {
            ShowCompletionUI();
        }
        else
        {
            HideCompletionUI();
        }
    }

    private void UpdateProgressUI()
    {
        if (progressText != null)
        {
            progressText.text = progressPrefix + collectedPieces.Count + " / " + totalPiecesRequired;
        }
    }

    private void ShowCompletionUI()
    {
        completionShown = true;

        if (completionPanel != null)
        {
            completionPanel.SetActive(true);
            completionPanel.transform.SetAsLastSibling();
        }

        if (completionText != null)
        {
            completionText.text = finalMessage;
        }

        if (completionImage != null)
        {
            completionImage.gameObject.SetActive(true);
        }
    }

    private void HideCompletionUI()
    {
        if (completionPanel != null)
        {
            completionPanel.SetActive(false);
        }
    }

    public void RestartProgress()
    {
        collectedPieces.Clear();
        completionShown = false;
        UpdateProgressUI();
        HideCompletionUI();

        if (!string.IsNullOrEmpty(mapSceneName))
        {
            SceneManager.LoadScene(mapSceneName);
        }
    }
}