using UnityEngine;
using UnityEngine.Events;
using TMPro;

public class PieceCounter : MonoBehaviour
{
    public static PieceCounter Instance;

    [Header("Interfaz")]
    public TMP_Text piecesText;
    public int totalPieces = 10;

    [Header("Evento al completar")]
    public UnityEvent onAllPiecesCollected;

    private int collectedPieces = 0;
    private bool completedTriggered = false;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        UpdateUI();
    }

    public void AddPiece(int amount = 1)
    {
        collectedPieces += amount;
        UpdateUI();

        if (!completedTriggered && collectedPieces >= totalPieces)
        {
            completedTriggered = true;
            onAllPiecesCollected?.Invoke();
        }
    }

    private void UpdateUI()
    {
        if (piecesText != null)
        {
            piecesText.text = "Piezas: " + collectedPieces + " / " + totalPieces;
        }
    }
}