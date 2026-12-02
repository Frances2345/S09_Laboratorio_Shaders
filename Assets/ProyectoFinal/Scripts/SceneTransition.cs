using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class SceneTransition : MonoBehaviour
{
    public static SceneTransition Instance { get; private set; }

    [SerializeField] private float fadeDuration = 0.6f;

    private CanvasGroup fadeGroup;
    private bool transitioning;

    public static SceneTransition Ensure()
    {
        if (Instance != null)
            return Instance;

        var go = new GameObject("SceneTransition");
        return go.AddComponent<SceneTransition>();
    }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
        BuildOverlay();
    }

    private void BuildOverlay()
    {
        var canvas = RuntimeUI.CreateCanvas("FadeCanvas", 32000);
        canvas.transform.SetParent(transform, false);

        var imageGO = new GameObject("Fade", typeof(Image), typeof(CanvasGroup));
        imageGO.transform.SetParent(canvas.transform, false);

        var image = imageGO.GetComponent<Image>();
        image.color = Color.black;
        image.raycastTarget = false;

        var rect = image.rectTransform;
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;

        fadeGroup = imageGO.GetComponent<CanvasGroup>();
        fadeGroup.alpha = 0f;
        fadeGroup.blocksRaycasts = false;
        fadeGroup.interactable = false;
    }

    public void StartTransition(string sceneName)
    {
        if (transitioning)
            return;

        StartCoroutine(TransitionRoutine(sceneName));
    }

    private IEnumerator TransitionRoutine(string sceneName)
    {
        transitioning = true;

        if (fadeGroup == null)
            BuildOverlay();

        fadeGroup.blocksRaycasts = true;

        float t = 0f;
        while (t < fadeDuration)
        {
            t += Time.unscaledDeltaTime;
            fadeGroup.alpha = Mathf.Clamp01(t / fadeDuration);
            yield return null;
        }
        fadeGroup.alpha = 1f;
        yield return new WaitForSecondsRealtime(0.05f);

        Time.timeScale = 1f;

        if (!Application.CanStreamedLevelBeLoaded(sceneName))
        {
            Debug.LogError("La escena '" + sceneName + "' no está en Build Settings.");

            t = 0f;
            while (t < fadeDuration)
            {
                t += Time.unscaledDeltaTime;
                fadeGroup.alpha = 1f - Mathf.Clamp01(t / fadeDuration);
                yield return null;
            }
            fadeGroup.alpha = 0f;
            fadeGroup.blocksRaycasts = false;
            transitioning = false;
            yield break;
        }

        SceneManager.LoadScene(sceneName);

        yield return null;
        yield return null;

        t = 0f;
        while (t < fadeDuration)
        {
            t += Time.unscaledDeltaTime;
            fadeGroup.alpha = 1f - Mathf.Clamp01(t / fadeDuration);
            yield return null;
        }
        fadeGroup.alpha = 0f;
        fadeGroup.blocksRaycasts = false;
        transitioning = false;
    }

    public void Winning() => StartTransition("WinnerScene");
}
