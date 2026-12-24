using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class SceneFader : MonoBehaviour
{
    [SerializeField] private float _fadeDuration = 0.35f;

    private Image _fadeImage;
    private bool _isFading;

    public static SceneFader Instance { get; private set; }
    public bool IsFading => _isFading;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Bootstrap()
    {
        if (Instance != null)
        {
            return;
        }

        GameObject faderObject = new GameObject("SceneFader");
        faderObject.AddComponent<SceneFader>();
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
        BuildCanvas();
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }

    public void LoadScene(string sceneName)
    {
        if (_isFading || string.IsNullOrEmpty(sceneName))
        {
            return;
        }

        AudioManager.Instance?.PlayUiWhoosh();
        StartCoroutine(LoadSceneRoutine(sceneName));
    }

    public void FadeIn()
    {
        if (!_isFading)
        {
            StartCoroutine(FadeRoutine(_fadeImage.color.a, 0f));
        }
    }

    private IEnumerator LoadSceneRoutine(string sceneName)
    {
        _isFading = true;
        yield return FadeRoutine(_fadeImage.color.a, 1f);

        Time.timeScale = 1f;
        SceneManager.LoadScene(sceneName);
        yield return null;
        yield return FadeRoutine(1f, 0f);
        _isFading = false;
    }

    private IEnumerator FadeRoutine(float from, float to)
    {
        float elapsed = 0f;
        while (elapsed < _fadeDuration)
        {
            elapsed += Time.unscaledDeltaTime;
            SetAlpha(Mathf.Lerp(from, to, Mathf.Clamp01(elapsed / _fadeDuration)));
            yield return null;
        }

        SetAlpha(to);
    }

    private void SetAlpha(float alpha)
    {
        if (_fadeImage == null)
        {
            return;
        }

        Color color = _fadeImage.color;
        color.a = alpha;
        _fadeImage.color = color;
    }

    private void BuildCanvas()
    {
        GameObject canvasObject = new GameObject("Fade Canvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        canvasObject.transform.SetParent(transform, false);

        Canvas canvas = canvasObject.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 1000;

        GameObject imageObject = new GameObject("Fade Image", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        imageObject.transform.SetParent(canvasObject.transform, false);

        RectTransform rect = imageObject.GetComponent<RectTransform>();
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;

        _fadeImage = imageObject.GetComponent<Image>();
        _fadeImage.color = new Color(0f, 0f, 0f, 0f);
        _fadeImage.raycastTarget = false;
    }
}
