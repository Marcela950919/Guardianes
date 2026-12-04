using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    public InputAction MoveAction;

    public float walkSpeed = 2.0f;
    public float turnSpeed = 120f;

    Rigidbody m_Rigidbody;
    Animator m_Animator;
    Vector2 m_Input;

    void Start()
    {
        m_Rigidbody = GetComponent<Rigidbody>();
        m_Animator = GetComponentInChildren<Animator>();
        MoveAction.Enable();
    }

    void FixedUpdate()
    {
        m_Input = MoveAction.ReadValue<Vector2>();

        float turnInput = m_Input.x;
        float moveInput = m_Input.y;

        bool isMoving = !Mathf.Approximately(moveInput, 0f) || !Mathf.Approximately(turnInput, 0f);

        if (m_Animator != null)
        {
            m_Animator.SetBool("IsWalking", isMoving);
        }

        if (!Mathf.Approximately(turnInput, 0f))
        {
            float yaw = turnInput * turnSpeed * Time.fixedDeltaTime;
            Quaternion turnRotation = Quaternion.Euler(0f, yaw, 0f);
            m_Rigidbody.MoveRotation(m_Rigidbody.rotation * turnRotation);
        }

        if (!Mathf.Approximately(moveInput, 0f))
        {
            Vector3 moveDirection = transform.forward * moveInput;
            m_Rigidbody.MovePosition(m_Rigidbody.position + moveDirection * walkSpeed * Time.fixedDeltaTime);
        }
    }
}