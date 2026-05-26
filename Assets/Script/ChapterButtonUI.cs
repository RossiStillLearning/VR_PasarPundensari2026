using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ChapterButtonUI : MonoBehaviour
{
    public ChapterData chapterData;
    public GameObject modalPrefab;

    public void OnClickChapterButton()
    {
        if (chapterData == null || modalPrefab == null)
        {
            Debug.LogWarning("ChapterButtonUI: ChapterData atau ModalPrefab belum diisi.");
            return;
        }

        ModalManager.Instance.ToggleModal(modalPrefab, chapterData, gameObject);
    }
}
