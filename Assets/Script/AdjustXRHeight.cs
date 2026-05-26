using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR;

public class AdjustXRHeight : MonoBehaviour
{
    public Transform cameraTransform;
    public CharacterController characterController;

    void Update()
    {
        if (cameraTransform == null || characterController == null) return;

        Vector3 center = cameraTransform.localPosition;
        characterController.height = center.y;
        characterController.center = new Vector3(center.x, center.y / 2, center.z);
    }
}
