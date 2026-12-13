using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using TMPro;

public class MarioMapNavigation : MonoBehaviour
{
    [Header("Path Settings")]
    public MapNode currentNode;
    public float moveSpeed = 6000f;
    public float heightOffset = 0f;

    [Header("Character Animation")]
    public Animator characterAnimator;
    public Transform characterModel;
    public float rotationSpeed = 12f;

    [Header("UI Prompt")]
    public GameObject promptPanel;
    public TextMeshProUGUI promptText;

    private bool isMoving = false;
    private static readonly int IsWalkingHash = Animator.StringToHash("IsWalking");

    void Start()
    {
        if (characterAnimator == null)
            characterAnimator = GetComponentInChildren<Animator>();

        if (currentNode != null)
        {
            transform.position = GetNodePosition(currentNode);
            UpdatePrompt();
        }
        else
        {
            HidePrompt();
        }

        SetWalkingAnimation(false);
    }

    void Update()
    {
        if (currentNode == null || Keyboard.current == null) return;

        // Move smoothly from one node to the next and play walk animation
        if (isMoving)
        {
            Vector3 targetPosition = GetNodePosition(currentNode);
            Vector3 direction = targetPosition - transform.position;
            direction.y = 0f;

            if (characterModel != null && direction.sqrMagnitude > 0.01f)
            {
                Quaternion targetRotation = Quaternion.LookRotation(direction);
                characterModel.rotation = Quaternion.Slerp(characterModel.rotation, targetRotation, rotationSpeed * Time.deltaTime);
            }

            transform.position = Vector3.MoveTowards(transform.position, targetPosition, moveSpeed * Time.deltaTime);

            if (Vector3.Distance(transform.position, targetPosition) < 5f)
            {
                transform.position = targetPosition;
                isMoving = false;
                SetWalkingAnimation(false);
                UpdatePrompt();
            }
            return;
        }

        // Read directional input (WASD or Arrow keys) when stationary on a node
        MapNode nextNode = null;

        if (Keyboard.current.wKey.wasPressedThisFrame || Keyboard.current.upArrowKey.wasPressedThisFrame)
            nextNode = currentNode.upNode;
        else if (Keyboard.current.sKey.wasPressedThisFrame || Keyboard.current.downArrowKey.wasPressedThisFrame)
            nextNode = currentNode.downNode;
        else if (Keyboard.current.aKey.wasPressedThisFrame || Keyboard.current.leftArrowKey.wasPressedThisFrame)
            nextNode = currentNode.leftNode;
        else if (Keyboard.current.dKey.wasPressedThisFrame || Keyboard.current.rightArrowKey.wasPressedThisFrame)
            nextNode = currentNode.rightNode;

        if (nextNode != null)
        {
            currentNode = nextNode;
            isMoving = true;
            SetWalkingAnimation(true);
            HidePrompt();
        }

        // Load the level scene when pressing ENTER
        if (Keyboard.current.enterKey.wasPressedThisFrame || Keyboard.current.numpadEnterKey.wasPressedThisFrame)
        {
            if (!string.IsNullOrEmpty(currentNode.targetSceneName))
            {
                HidePrompt();
                SceneManager.LoadScene(currentNode.targetSceneName);
            }
        }
    }

    private void SetWalkingAnimation(bool walking)
    {
        if (characterAnimator != null)
        {
            characterAnimator.SetBool(IsWalkingHash, walking);
        }
    }

    private Vector3 GetNodePosition(MapNode node)
    {
        return new Vector3(node.transform.position.x, node.transform.position.y + heightOffset, node.transform.position.z);
    }

    private void UpdatePrompt()
    {
        if (promptPanel != null) promptPanel.SetActive(true);
        if (promptText != null)
        {
            promptText.text = $"{currentNode.locationName}\nPress ENTER to start";
        }
    }

    private void HidePrompt()
    {
        if (promptText != null) promptText.text = string.Empty;
        if (promptPanel != null) promptPanel.SetActive(false);
    }
}