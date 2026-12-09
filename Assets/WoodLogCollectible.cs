using UnityEngine;

/// <summary>
/// Detects when the player collects a wood log during the Artisan's timed quest.
/// </summary>
public class WoodLogCollectible : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (ArtisanQuest.instance != null)
            {
                ArtisanQuest.instance.CollectLog();
            }
            gameObject.SetActive(false);
        }
    }
}