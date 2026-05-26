using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class ChapterModalManager : MonoBehaviour
{
    public TextMeshProUGUI titleText;
    public TextMeshProUGUI narrativeText;
    public AudioSource voiceOverAudio;
    public GameObject closeButton;
    public CanvasGroup canvasGroup;
    
    public ChapterData chapterData; // ← Tambahkan untuk Trigger reference

    public void ShowFromTrigger()
    {
        // ⛔️ Cegah VO + Popup jika global dimatikan
        if (GlobalPopupControl.Instance != null && !GlobalPopupControl.Instance.IsPopupAllowed())
        {
            Debug.Log("❌ VO/Popup diblokir GlobalPopupControl.");
            return;
        }

        if (chapterData != null)
        {
            Show(chapterData.title, chapterData.narrativeText, chapterData.voiceOverClip);
        }
        else
        {
            Debug.LogWarning("ChapterData belum diset!");
        }
    }

    public void Show(string title, string narrative, AudioClip voiceClip)
    {
        titleText.text = title;
        narrativeText.text = narrative;

        if (voiceOverAudio != null && voiceClip != null)
        {
            voiceOverAudio.clip = voiceClip;
            voiceOverAudio.volume = 2.0f; // Lebih keras dari default (1.0)
            voiceOverAudio.Play();
        }

        if (canvasGroup != null)
        {
            canvasGroup.alpha = 1f;
            canvasGroup.interactable = true;
            canvasGroup.blocksRaycasts = true;
        }

        if (closeButton != null)
            closeButton.SetActive(true);
    }

    private void OnEnable()
    {
        // Turunkan volume BGM saat modal aktif
        if (ModalManager.Instance != null && ModalManager.Instance.bgm != null)
        {
            Debug.Log("🔇 [ChapterModalManager] Fade BGM");
            ModalManager.Instance.bgm.FadeToVolume(0.03f, 0.5f);;
        }
    }

    private void OnDisable()
    {
        // Naikkan volume saat modal ditutup
        if (ModalManager.Instance != null && ModalManager.Instance.bgm != null)
        {
            Debug.Log("🔊 [ChapterModalManager] Resume BGM");
            ModalManager.Instance.bgm.FadeToVolume(0.7f, 0.5f);
        }
    }



    public void OnCloseClicked()
    {
        if (voiceOverAudio != null)
            voiceOverAudio.Stop();

        gameObject.SetActive(false);
    }
}
