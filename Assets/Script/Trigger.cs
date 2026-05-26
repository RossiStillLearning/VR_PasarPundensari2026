using System.Collections;
using System.Collections.Generic;
using System;
using UnityEngine;
using UnityEngine.Events;

public class Trigger : MonoBehaviour
{
    [SerializeField] private bool destroyOnTriggerEnter = false;
    [SerializeField] private string tagFilter = "Player";
    [SerializeField] private GameObject modalPrefab;
    [SerializeField] private ChapterData chapterData;

    private GameObject currentModal;

    private void OnTriggerEnter(Collider other)
    {
        if (!string.IsNullOrEmpty(tagFilter) && !other.CompareTag(tagFilter)) return;

        if (currentModal == null)
        {
            ShowModal();
        }

        if (destroyOnTriggerEnter)
        {
            Destroy(gameObject);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (!string.IsNullOrEmpty(tagFilter) && !other.CompareTag(tagFilter)) return;

        if (currentModal != null)
        {
            Destroy(currentModal);
            currentModal = null;
        }
    }

    private void ShowModal()
    {
        Transform cam = Camera.main.transform;
        Vector3 spawnPos = cam.position + cam.forward * 1.5f + Vector3.down * 0.4f;
        Quaternion spawnRot = Quaternion.LookRotation(Quaternion.Euler(45f, 0f, 0f) * cam.forward);

        currentModal = Instantiate(modalPrefab, spawnPos, spawnRot);
        currentModal.transform.localScale = Vector3.one * 0.004f;

        var modal = currentModal.GetComponent<ChapterModalManager>();
        if (modal != null)
        {
            modal.Show(chapterData.title, chapterData.narrativeText, chapterData.voiceOverClip);
        }
    }
}
