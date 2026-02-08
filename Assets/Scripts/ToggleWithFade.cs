using UnityEngine;
using System.Collections;

public class ToggleWithFade : MonoBehaviour
{
    public AudioSource audioSource;
    public float fadeOutTime = 3f;
    private Coroutine fadeRoutine = null;

    public void Toggle()
    {
        if (audioSource.isPlaying)
        {
            // Если играет — запустить фейдаут
            if (fadeRoutine != null)
                StopCoroutine(fadeRoutine);
            fadeRoutine = StartCoroutine(FadeOutAndStop());
        }
        else
        {
            // Если не играет — включить звук
            if (fadeRoutine != null)
                StopCoroutine(fadeRoutine);
            audioSource.volume = 1f;
            audioSource.Play();
        }
    }

    private IEnumerator FadeOutAndStop()
    {
        float timer = 0f;
        while (timer < fadeOutTime)
        {
            timer += Time.deltaTime;
            audioSource.volume = Mathf.Lerp(1f, 0f, timer / fadeOutTime);
            yield return null;
        }
        audioSource.Stop();
        audioSource.volume = 1f; // Сброс громкости для следующего включения
    }
}