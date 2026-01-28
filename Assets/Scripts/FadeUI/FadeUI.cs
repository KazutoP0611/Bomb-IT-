using System.Collections;
using UnityEngine;

public class FadeUI : MonoBehaviour
{
    public static FadeUI instance;

    [SerializeField] private CanvasGroup canvasGroup;
    [SerializeField] private float fadeDuration = 0.5f;

    public Coroutine fadeCoroutine { get; private set; }

    private void Start()
    {
        FadeOut();
    }

    public void FadeIn()
    {
        canvasGroup.blocksRaycasts = true;
        DoFade(1);
    }

    public void FadeOut()
    {
        DoFade(0);
    }

    public void DoFade(float targetAlpha)
    {
        if (fadeCoroutine != null)
            StopCoroutine(fadeCoroutine);

        fadeCoroutine = StartCoroutine(DoFadeCo(targetAlpha));
    }

    IEnumerator DoFadeCo(float targetAlpha)
    {
        float time = 0;
        float startAlpha = canvasGroup.alpha;

        while (time < fadeDuration)
        {
            time += Time.deltaTime;
            canvasGroup.alpha = Mathf.Lerp(startAlpha, targetAlpha, time / fadeDuration);

            yield return null;
        }

        canvasGroup.alpha = targetAlpha;

        if (targetAlpha < 1)
            canvasGroup.blocksRaycasts = false;
    }
}
