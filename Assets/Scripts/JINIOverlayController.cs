using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class JINIOverlayController : MonoBehaviour
{
    [Header("Full Screen Overlay")]
    public CanvasGroup overlayCanvas;
    public Text statusText;

    [Header("Fade Settings")]
    public float fadeDuration = 1f;

    private Coroutine fadeRoutine;

    public void ShowOverlay()
    {
        if (fadeRoutine != null)
            StopCoroutine(fadeRoutine);

        fadeRoutine = StartCoroutine(FadeTo(1f));
    }

    public void HideOverlay()
    {
        if (fadeRoutine != null)
            StopCoroutine(fadeRoutine);

        fadeRoutine = StartCoroutine(FadeTo(0f));
    }

    public void SetStatus(string message)
    {
        if (statusText != null)
            statusText.text = message;
    }

    private IEnumerator FadeTo(float targetAlpha)
    {
        if (overlayCanvas == null)
            yield break;

        float startAlpha = overlayCanvas.alpha;
        float elapsed = 0f;

        overlayCanvas.interactable = targetAlpha > 0f;
        overlayCanvas.blocksRaycasts = targetAlpha > 0f;

        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;

            overlayCanvas.alpha = Mathf.Lerp(
                startAlpha,
                targetAlpha,
                elapsed / fadeDuration
            );

            yield return null;
        }

        overlayCanvas.alpha = targetAlpha;
        fadeRoutine = null;
    }
}