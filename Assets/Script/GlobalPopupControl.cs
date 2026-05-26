using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GlobalPopupControl : MonoBehaviour
{
    public static GlobalPopupControl Instance;

    [Header("Control Setting")]
    public bool popupEnabled = true; // Default aktif

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
        }
        else
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);

            // Ambil status dari PlayerPrefs saat start
            if (PlayerPrefs.HasKey("PopupEnabled"))
                popupEnabled = PlayerPrefs.GetInt("PopupEnabled") == 1;
        }
    }

    public void SetPopupState(bool state)
    {
        popupEnabled = state;
        PlayerPrefs.SetInt("PopupEnabled", state ? 1 : 0); // Simpan status
        PlayerPrefs.Save();
        Debug.Log("📢 Global Popup State = " + popupEnabled);
    }

    public bool IsPopupAllowed()
    {
        return popupEnabled;
    }
}
