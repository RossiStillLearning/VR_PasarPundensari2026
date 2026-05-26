using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LookAtCameraFlat : MonoBehaviour
{
    private Transform cameraTransform;

    void Start()
    {
        if (Camera.main != null)
            cameraTransform = Camera.main.transform;
    }

    void LateUpdate()
    {
        if (cameraTransform == null) return;

        Vector3 direction = transform.position - cameraTransform.position;
        direction.y = 0f;

        if (direction.sqrMagnitude > 0.01f) // anti-getar jika terlalu dekat
        {
            transform.forward = direction.normalized;
        }
    }
}
