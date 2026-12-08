using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneTransition : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private CanvasGroup canvasGroup;

    [SerializeField]
    private float fadeOutDuration = 0.5f;

    [SerializeField]
    private float fadeInDuration = 0.5f;


    private Coroutine currentFade;


    void Start()
    {

        canvasGroup.alpha = 1f;
        FadeIn();
    }


    void Update()
    {
        
    }

    private void Awake()
    {
        if (canvasGroup == null)
        {
            canvasGroup = GetComponent<CanvasGroup>();
        }
    }

    private IEnumerator Fade(float targetAlpha, float duration)
    {

        float startAlpha = canvasGroup.alpha;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;

            canvasGroup.alpha = Mathf.Lerp(startAlpha, targetAlpha, elapsed / duration);

            yield return null;
        }

        canvasGroup.alpha = targetAlpha;

    }

    private void StartFade(float targetAlpha, float duration)
    {
        if (currentFade != null)
        {
            StopCoroutine(currentFade);
        }

        currentFade = StartCoroutine(Fade(targetAlpha, duration));
    }

    public void FadeOut()
    {
        StartFade(1f, fadeOutDuration);
    }

    public void FadeIn()
    {

        StartFade(0f, fadeInDuration);
    }

    public void LoadScene(string sceneName)
    {
        StartCoroutine(LoadSceneRoutine(sceneName));
    }

    private IEnumerator LoadSceneRoutine(string sceneName)
    {
        yield return Fade(1f, fadeOutDuration);

        SceneManager.LoadScene(sceneName);
    }

}
