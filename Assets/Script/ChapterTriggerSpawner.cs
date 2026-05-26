using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ChapterTriggerSpawner : MonoBehaviour
{
    public ChapterData chapterData;
    public GameObject modalPrefab;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") || other.CompareTag("XR Origin (XR Rig)"))
        {
            ModalManager.Instance.ToggleModal(modalPrefab, chapterData, gameObject);
        }
    }
}
