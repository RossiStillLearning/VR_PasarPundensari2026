using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FollowCameraSticky : MonoBehaviour
{
    public Vector3 offset = new Vector3(0f, -0.3f, 1.5f); // Tengah & bawah
    public float followSpeed = 5f;

    private Transform cam;

    private void Start()
    {
        cam = Camera.main?.transform;
    }

    private void LateUpdate()
    {
        if (cam == null) return;

        // Posisi target = depan kamera + offset
        Vector3 targetPos = cam.position + cam.forward * offset.z + cam.up * offset.y + cam.right * offset.x;
        transform.position = Vector3.Lerp(transform.position, targetPos, Time.deltaTime * followSpeed);

        // Rotasi = selalu hadap kamera, tapi jaga tetap rata horizontal (y only)
        Vector3 lookDir = cam.position - transform.position;
        lookDir.y = 0; // Jangan miring ke atas/bawah

        if (lookDir != Vector3.zero)
            transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(lookDir), Time.deltaTime * followSpeed);
    }
}
