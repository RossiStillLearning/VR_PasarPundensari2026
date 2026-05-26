using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Collections;

public class BackgroundMusicController : MonoBehaviour
{
    public AudioSource backgroundMusic;

    public void FadeToVolume(float targetVolume, float duration)
    {
        StartCoroutine(FadeVolumeCoroutine(targetVolume, duration));
    }

    private IEnumerator FadeVolumeCoroutine(float targetVolume, float duration)
    {
        float startVolume = backgroundMusic.volume;
        float time = 0f;

        while (time < duration)
        {
            backgroundMusic.volume = Mathf.Lerp(startVolume, targetVolume, time / duration);
            time += Time.deltaTime;
            yield return null;
        }

        backgroundMusic.volume = targetVolume;
    }
}
