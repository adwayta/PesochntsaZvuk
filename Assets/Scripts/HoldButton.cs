using UnityEngine;
using UnityEngine.EventSystems;

public class HoldButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    public AudioSource audioSource;
    public float fadeOutTime = 3f;

    public void OnPointerDown(PointerEventData eventData)
    {
        if (audioSource == null) return;
        audioSource.volume = 1f;
        audioSource.Play();
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (audioSource == null) return;
        StartCoroutine(FadeOut());
    }

    private System.Collections.IEnumerator FadeOut()
    {
        float startVolume = audioSource.volume;
        float timer = 0f;

        while (timer < fadeOutTime && audioSource.isPlaying)
        {
            timer += Time.deltaTime;
            audioSource.volume = Mathf.Lerp(startVolume, 0f, timer / fadeOutTime);
            yield return null;
        }

        audioSource.Stop();
        audioSource.volume = 1f;
    }
}