using UnityEngine;

public class MapNode : MonoBehaviour
{
    [Header("Level Settings")]
    public string locationName = "Carnival Square";
    public string targetSceneName = "CarnivalMinigame";

    [Header("Connected Nodes")]
    public MapNode upNode;
    public MapNode downNode;
    public MapNode leftNode;
    public MapNode rightNode;

    // Draws yellow route lines in the Scene view to visualize connections
    private void OnDrawGizmos()
    {
        Gizmos.color = Color.yellow;
        if (upNode != null) Gizmos.DrawLine(transform.position, upNode.transform.position);
        if (downNode != null) Gizmos.DrawLine(transform.position, downNode.transform.position);
        if (leftNode != null) Gizmos.DrawLine(transform.position, leftNode.transform.position);
        if (rightNode != null) Gizmos.DrawLine(transform.position, rightNode.transform.position);
    }
}