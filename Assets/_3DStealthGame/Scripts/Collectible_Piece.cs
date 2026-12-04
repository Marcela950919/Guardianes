using UnityEngine;

public class Collectible_Piece : MonoBehaviour
{
    public int value = 1;
    private bool collected = false;

    private void OnTriggerEnter(Collider other)
    {
        if (collected) return;

        if (other.CompareTag("Player"))
        {
            collected = true;

            Collider col = GetComponent<Collider>();
            if (col != null)
            {
                col.enabled = false;
            }

            if (PieceCounter.Instance != null)
            {
                PieceCounter.Instance.AddPiece(value);
            }

            gameObject.SetActive(false);
        }
    }
}