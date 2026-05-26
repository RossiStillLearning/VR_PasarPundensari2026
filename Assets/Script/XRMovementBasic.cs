using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class XRMovementHeadBased : MonoBehaviour
{
    [SerializeField] private InputActionReference moveAction;
    [SerializeField] private float speed = 1.5f;
    [SerializeField] private Transform headTransform;

    private CharacterController characterController;

    void Start()
    {
        characterController = GetComponent<CharacterController>();
        if (headTransform == null && Camera.main != null)
            headTransform = Camera.main.transform;
    }

    void Update()
    {
        Vector2 input = moveAction.action.ReadValue<Vector2>();
        Vector3 move = new Vector3(input.x, 0, input.y);

        Vector3 forward = new Vector3(headTransform.forward.x, 0, headTransform.forward.z).normalized;
        Vector3 right = new Vector3(headTransform.right.x, 0, headTransform.right.z).normalized;
        Vector3 direction = forward * move.z + right * move.x;

        characterController.Move(direction * speed * Time.deltaTime);
    }

    private void OnEnable() => moveAction.action.Enable();
    private void OnDisable() => moveAction.action.Disable();
}
