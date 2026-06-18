using System.Collections;
using _Root.Scripts.Core;
using UnityEngine;

namespace _Root.Scripts.UI
{
    public class ScreenFader : MonoBehaviour
    {
        public CanvasGroup canvasGroup;
        public float fadeDuration = 1.5f;

        private Coroutine activeFade;

        private void OnEnable()
        {
            EventBus.OnFadeOutRequest += HandleFadeOutRequest;
            EventBus.OnFadeInRequest += HandleFadeInRequest;
        }

        private void OnDisable()
        {
            EventBus.OnFadeOutRequest -= HandleFadeOutRequest;
            EventBus.OnFadeInRequest -= HandleFadeInRequest;
            if (activeFade != null)
            {
                StopCoroutine(activeFade);
                activeFade = null;
            }
        }

        private void HandleFadeOutRequest()
        {
            if (activeFade != null)
                StopCoroutine(activeFade);
            activeFade = StartCoroutine(Fade(1f));
        }

        private void HandleFadeInRequest()
        {
            if (activeFade != null)
                StopCoroutine(activeFade);
            activeFade = StartCoroutine(Fade(0f));
        }

        private void Start()
        {
            if (canvasGroup != null)
                canvasGroup.alpha = 1f;
            EventBus.RequestFadeIn();
        }

        private IEnumerator Fade(float targetAlpha)
        {
            if (canvasGroup == null)
                yield break;

            float startAlpha = canvasGroup.alpha;
            float time = 0f;

            while (time < fadeDuration)
            {
                if (this == null || canvasGroup == null)
                    yield break;

                time += Time.deltaTime;
                canvasGroup.alpha = Mathf.Lerp(startAlpha, targetAlpha, time / fadeDuration);
                yield return null;
            }

            if (canvasGroup != null)
                canvasGroup.alpha = targetAlpha;

            activeFade = null;
        }
    }
}