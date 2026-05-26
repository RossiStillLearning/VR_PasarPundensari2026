// Assets/Scripts/SplashFade.cs

using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
#if UNITY_XR_MANAGEMENT
using UnityEngine.XR.Management;
#endif

public class SplashFade : MonoBehaviour
{
    public CanvasGroup splashCanvasGroup;
    public float fadeDuration = 1f;
    public float waitAfterFadeIn = 0f;
    public string nextSceneName = "MainScene";

    void Start()
    {
        StartCoroutine(HandleSplashSequence());
    }

    IEnumerator HandleSplashSequence()
    {
        yield return StartCoroutine(DisableVR());

        yield return StartCoroutine(Fade(0.5f, 1f)); // Fade in
        yield return new WaitForSeconds(waitAfterFadeIn);
        yield return StartCoroutine(Fade(1f, 1f)); // Fade out

        SceneManager.LoadScene(nextSceneName);
    }

    IEnumerator Fade(float from, float to)
    {
        float elapsed = 0f;
        splashCanvasGroup.alpha = from;

        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;
            splashCanvasGroup.alpha = Mathf.Lerp(from, to, elapsed / fadeDuration);
            yield return null;
        }

        splashCanvasGroup.alpha = to;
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
