using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class XRHeadBasedLocomotion : MonoBehaviour
{
    [SerializeField] private InputActionReference moveAction;
    [SerializeField] private Transform headTransform;
    [SerializeField] private float moveSpeed = 1.5f;
    [SerializeField] private float gravity = -9.81f;

    private CharacterController characterController;
    private float verticalVelocity;

    private void Start()
    {
        characterController = GetComponent<CharacterController>();
        if (headTransform == null && Camera.main != null)
            headTransform = Camera.main.transform;
    }

    private void Update()
    {
        Vector2 input = moveAction.action.ReadValue<Vector2>();
        Vector3 direction = new Vector3(input.x, 0f, input.y);

        Vector3 headForward = new Vector3(headTransform.forward.x, 0, headTransform.forward.z).normalized;
        Vector3 headRight = new Vector3(headTransform.right.x, 0, headTransform.right.z).normalized;
        Vector3 move = headForward * direction.z + headRight * direction.x;

        // Apply gravity
        if (characterController.isGrounded && verticalVelocity < 0f)
        {
            verticalVelocity = -1f; // small downward force to keep grounded
        }
        else
        {
            verticalVelocity += gravity * Time.deltaTime;
        }

        move.y = verticalVelocity;

        characterController.Move(move * moveSpeed * Time.deltaTime);
    }

    private void OnEnable() => moveAction?.action.Enable();
    private void OnDisable() => moveAction?.action.Disable();
}
