using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class SceneLoader : MonoBehaviour
{
    public static SceneLoader Instance { get; private set; }

    public static bool IsNormalFlow { get; set; } = true;

    [Header("Transition Settings")]
    [SerializeField] private Image fadeImage;
    [SerializeField] private float fadeDuration = 1f;
    [SerializeField] private Color fadeColor = Color.black;

    [Header("Loading Screen")]
    [SerializeField] private GameObject loadingScreen;
    [SerializeField] private Slider progressBar;
    [SerializeField] private TMP_Text loadingText;
    [SerializeField] private TMP_Text progressText;
    [SerializeField] private CanvasGroup loadingGroup;
    [SerializeField] private float minLoadTime = 2.5f;

    [Header("Visual Effects")]
    [SerializeField] private Transform loadingIcon;
    [SerializeField] private float iconRotateSpeed = 180f;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            InitializeUI();
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void InitializeUI()
    {
        fadeImage.color = fadeColor;
        fadeImage.gameObject.SetActive(true);
        loadingScreen.SetActive(false);
        
        if (!loadingScreen.TryGetComponent(out loadingGroup))
        {
            loadingGroup = loadingScreen.AddComponent<CanvasGroup>();
        }
        loadingGroup.alpha = 0;
    }

    public void LoadScene(string sceneName){
        if(IsNormalFlow == false)
        {
            StartCoroutine(LoadSceneSequence("GameStart"));
        }
        else
        {
            StartCoroutine(LoadSceneSequence(sceneName));
        }
    } 

    public void LoadStartGame(string sceneName)
    {
        StartCoroutine(LoadSceneSequence(sceneName));
    }

    private IEnumerator LoadSceneSequence(string sceneName)
    {
        // 资源清理
        yield return CleanupResources();

        // 过渡进入
        yield return StartCoroutine(EnterTransition());

        // 异步加载
        var (operation, progressHandler) = CreateAsyncOperation(sceneName);
        yield return HandleAsyncLoading(operation, progressHandler);

        // 过渡退出
        yield return StartCoroutine(ExitTransition());
    }

    private IEnumerator CleanupResources()
    {
        var unloadOp = Resources.UnloadUnusedAssets();
        while (!unloadOp.isDone) yield return null;
        System.GC.Collect();
    }

    private IEnumerator EnterTransition()
    {
        // 先激活确保布局计算
        loadingScreen.SetActive(true);
        yield return null; // 等待一帧完成UI布局

        // 重置初始状态
        fadeImage.color = new Color(fadeColor.r, fadeColor.g, fadeColor.b, 1); // 初始全黑
        loadingGroup.alpha = 0;

        float t = 0;
        while (t < fadeDuration)
        {
            t += Time.deltaTime;
            float ratio = t / fadeDuration;

            // 只操作loadingGroup的透明度
            loadingGroup.alpha = ratio;

            // 移除fadeImage的透明度操作
            if (loadingIcon)
                loadingIcon.Rotate(Vector3.forward, iconRotateSpeed * Time.deltaTime);

            yield return null;
        }

        // 确保最终状态
        loadingGroup.alpha = 1;
    }

    private (AsyncOperation, ProgressHandler) CreateAsyncOperation(string sceneName)
    {
        var operation = SceneManager.LoadSceneAsync(sceneName);
        operation.allowSceneActivation = false;
        return (operation, new ProgressHandler(minLoadTime));
    }

    private IEnumerator HandleAsyncLoading(AsyncOperation operation, ProgressHandler progress)
    {
        while (!progress.IsReady)
        {
            progress.Update(operation.progress, Time.deltaTime);
            UpdateProgressUI(progress.Value, progress.IsLoadingComplete);
            
            if (progress.CanActivateScene)
                operation.allowSceneActivation = true;

            yield return null;
        }
    }

    private IEnumerator ExitTransition()
    {
        float t = 0;
        while (t < fadeDuration)
        {
            t += Time.deltaTime;
            float ratio = t / fadeDuration;
            fadeImage.color = new Color(fadeColor.r, fadeColor.g, fadeColor.b, ratio);
            loadingGroup.alpha = 1 - ratio;
            yield return null;
        }
        
        loadingScreen.SetActive(false);
        fadeImage.gameObject.SetActive(false);
    }

    private void UpdateProgressUI(float progress, bool isComplete)
    {
        progressBar.value = progress;
        string statusText = isComplete ? "准备进入..." : "加载资源...";
        
        loadingText.text = $"{statusText} {progress:P0}";
        if (progressText) progressText.text = $"{progress:P0}";
        
        if (loadingIcon && !isComplete)
            loadingIcon.Rotate(Vector3.forward, iconRotateSpeed * Time.deltaTime);
    }

    private class ProgressHandler
    {
        public float Value { get; private set; }
        public bool IsLoadingComplete { get; private set; }
        public bool CanActivateScene { get; private set; }
        public bool IsReady => CanActivateScene && Value >= 1f;

        private readonly float _minLoadTime;
        private float _elapsedTime;

        public ProgressHandler(float minLoadTime) => _minLoadTime = minLoadTime;

        public void Update(float operationProgress, float deltaTime)
        {
            _elapsedTime += deltaTime;
            IsLoadingComplete = operationProgress >= 0.9f;
            
            float loadProgress = Mathf.Clamp01(operationProgress / 0.9f);
            float timeProgress = Mathf.Clamp01(_elapsedTime / _minLoadTime);
            
            Value = Mathf.Max(loadProgress, timeProgress);
            CanActivateScene = IsLoadingComplete && _elapsedTime >= _minLoadTime;
        }
    }
}