using UnityEngine;

public class VRSpawner : MonoBehaviour
{
    public GameObject xrRig; // Drag XR Origin (XR Rig) ke sini
    public Transform spawnTingkat1;
    public Transform spawnTingkat2;
    public Transform spawnTingkat3;

    void Start()
    {
        // Pilih spawn point berdasarkan data static
        Transform targetSpawn = spawnTingkat1;
        switch (SpawnData.tingkatDipilih)
        {
            case 2:
                targetSpawn = spawnTingkat2;
                break;
            case 3:
                targetSpawn = spawnTingkat3;
                break;
        }

        // Pindahkan XR Rig
        xrRig.transform.position = targetSpawn.position;
        xrRig.transform.rotation = targetSpawn.rotation;

        // Reset Camera Offset (opsional, penting jika tracking override posisi)
        Transform cameraOffset = xrRig.transform.Find("Camera Offset");
        if (cameraOffset != null)
        {
            cameraOffset.localPosition = Vector3.zero;
        }
    }
}
