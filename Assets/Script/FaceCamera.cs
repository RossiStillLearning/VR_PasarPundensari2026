using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FaceCamera : MonoBehaviour
{
    private Transform cam;

    void Start()
    {
        cam = Camera.main.transform;
    }

    void Update()
    {
        if (cam == null) return;

        // Lihat ke kamera, tapi tetap tegak (hanya Y-axis)
        Vector3 lookDir = transform.position - cam.position;
        lookDir.y = 0; // jaga tetap tegak

        transform.rotation = Quaternion.LookRotation(lookDir);
    }
}

