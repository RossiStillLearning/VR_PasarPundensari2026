using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ReliefInteractionHandler : MonoBehaviour
{
    public ReliefData reliefData;           // drag asset ScriptableObject-nya
    public GameObject modalPrefab;          // drag prefab ReliefModal ke sini
    public Transform modalSpawnPoint;       // optional: posisi muncul popup

    private GameObject currentModal;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("PlayerHand") && currentModal == null)
        {
            // Spawn modal UI
            Vector3 spawnPos = modalSpawnPoint != null ? modalSpawnPoint.position : transform.position + Vector3.forward * 2f;

            currentModal = Instantiate(modalPrefab, spawnPos, Quaternion.identity);

            // Tampilkan data ke modal
            var modalManager = currentModal.GetComponent<ChapterModalManager>();
            modalManager.Show(reliefData.title, reliefData.narrativeText, reliefData.voiceOverClip);
        }
    }
}
