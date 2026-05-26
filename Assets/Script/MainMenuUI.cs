using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MainMenuUI : MonoBehaviour
{
    public Toggle popupToggle;

    void Start()
    {
        // Sync toggle dari PlayerPrefs
        bool popupState = PlayerPrefs.GetInt("PopupEnabled", 1) == 1;
        popupToggle.isOn = popupState;

        // Apply langsung ke GlobalPopupControl jika sudah ada
        if (GlobalPopupControl.Instance != null)
            GlobalPopupControl.Instance.SetPopupState(popupState);

        popupToggle.onValueChanged.AddListener(OnPopupToggleChanged);
    }

    void OnPopupToggleChanged(bool state)
    {
        if (GlobalPopupControl.Instance != null)
            GlobalPopupControl.Instance.SetPopupState(state);
    }
}

