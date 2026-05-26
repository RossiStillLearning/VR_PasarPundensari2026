// Assets/Scripts/VRNo.cs

using System.Collections;
using UnityEngine;
#if UNITY_XR_MANAGEMENT
using UnityEngine.XR.Management;
#endif

public class VRNo : MonoBehaviour
{
    void Start()
    {
        StartCoroutine(DisableVR());
    }

    IEnumerator DisableVR()
    {
#if UNITY_XR_MANAGEMENT
        XRGeneralSettings xrSettings = XRGeneralSettings.Instance;
        if (xrSettings != null && xrSettings.Manager != null)
        {
            XRManagerSettings manager = xrSettings.Manager;
            if (manager.isInitializationComplete && manager.activeLoader != null)
            {
                manager.StopSubsystems();
                manager.DeinitializeLoader();
                Debug.Log("VR disabled for splash screen.");
            }
        }
#endif
        yield return null;
    }
}
