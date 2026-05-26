using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ModalManager : MonoBehaviour
{
    public static ModalManager Instance;

    private GameObject currentModal;
    private GameObject currentSource;

    public BackgroundMusicController bgm;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    public void ShowChapterFromTrigger(GameObject modalPrefab, ChapterData data)
    {
        ToggleModal(modalPrefab, data, gameObject);
    }

    public void ToggleModal(GameObject modalPrefab, ChapterData data, GameObject sourceGO)
    {
        // ⛔️ Cegah popup jika global switch dimatikan
        if (GlobalPopupControl.Instance != null && !GlobalPopupControl.Instance.IsPopupAllowed())
        {
            Debug.Log("❌ Popup/V0 dinonaktifkan oleh GlobalPopupControl.");
            CloseModal();
            return;
        }

        if (currentModal != null)
        {
            Destroy(currentModal);
        }

        if (bgm != null)
        {
            Debug.Log("🔇 Fade BGM to low");
            bgm.FadeToVolume(0.2f, 0.5f); // turunkan volume backsound
        }

        Vector3 offset = new Vector3(0, -0.4f, 1.2f);
        Vector3 spawnPos = Camera.main.transform.position +
                           Camera.main.transform.forward * offset.z +
                           Camera.main.transform.up * offset.y;

        Quaternion spawnRot = Quaternion.Euler(
            Camera.main.transform.eulerAngles.x + 45f,
            Camera.main.transform.eulerAngles.y,
            0f
        );

        currentModal = Instantiate(modalPrefab, spawnPos, spawnRot);
        currentModal.transform.localScale = Vector3.one * 0.004f;

        var canvas = currentModal.GetComponentInChildren<Canvas>();
        if (canvas != null)
            canvas.worldCamera = Camera.main;

        var modalManager = currentModal.GetComponent<ChapterModalManager>();
        if (modalManager != null)
            modalManager.Show(data.title, data.narrativeText, data.voiceOverClip);

        currentSource = sourceGO;
    }

    public void CloseModal()
    {
        if (currentModal != null)
            Destroy(currentModal);

        currentModal = null;
        currentSource = null;

        if (bgm != null)
        {
            Debug.Log("🔇 [ModalManager] PANGGIL FadeToVolume");
            bgm.FadeToVolume(0f, 0.5f);
        }
        else
        {
            Debug.LogError("❌ [ModalManager] BGM NULL! Drag BackgroundMusicController ke Inspector");
        }

    }
}
