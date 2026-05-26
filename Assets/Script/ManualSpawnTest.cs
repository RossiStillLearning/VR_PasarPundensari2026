using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ManualSpawnTest : MonoBehaviour
{
    public GameObject modalPrefab;
    public ReliefData reliefData;

    void Start()
    {
        Debug.Log("🧪 Modal test spawn started");

        var spawnPos = new Vector3(0, 1, 2); // Muncul di posisi ini
        var modal = Instantiate(modalPrefab, spawnPos, Quaternion.identity);

        Debug.Log("✅ Modal prefab instantiated");

        var manager = modal.GetComponent<ChapterModalManager>();
        manager.Show(reliefData.title, reliefData.narrativeText, reliefData.voiceOverClip);
    }
}

