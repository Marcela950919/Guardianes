using UnityEngine;

public class WoodPlayerMovement : MonoBehaviour
{
    // Speed of the character
    public float speed = 5f;
    public Animator characterAnimator;

    void Update()
    {
        // Get input from W, A, S, D or Arrow Keys
        float moveX = Input.GetAxis("Horizontal");
        float moveZ = Input.GetAxis("Vertical");

        // Create the movement direction
        Vector3 movement = new Vector3(moveX, 0f, moveZ);

        // Activar o desactivar animación de caminado
        bool isMoving = movement.magnitude > 0.01f;
        if (characterAnimator != null)
        {
            characterAnimator.SetBool("IsWalking", isMoving);
        }

        // Girar el modelo hacia la dirección en la que camina
        if (isMoving && characterAnimator != null)
        {
            Quaternion targetRotation = Quaternion.LookRotation(movement);
            characterAnimator.transform.rotation = Quaternion.Slerp(
                characterAnimator.transform.rotation,
                targetRotation,
                10f * Time.deltaTime
            );
        }

        // Move the character frame by frame
        transform.Translate(movement * speed * Time.deltaTime, Space.World);
    }
}